from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.oxml import OxmlElement
from docx.oxml.ns import qn

OUT = r"C:\Users\victo\Desktop\Work\Blabk Market\The Secret Shop Game Summary.docx"
doc = Document()
sec = doc.sections[0]
sec.top_margin = Inches(.68)
sec.bottom_margin = Inches(.65)
sec.left_margin = Inches(.78)
sec.right_margin = Inches(.78)

styles = doc.styles
normal = styles['Normal']
normal.font.name = 'Aptos'
normal.font.size = Pt(10)
normal.font.color.rgb = RGBColor(45, 43, 40)
normal.paragraph_format.space_after = Pt(5)
for name, size in [('Title', 28), ('Heading 1', 16), ('Heading 2', 11)]:
    s = styles[name]
    s.font.name = 'Aptos Display' if name == 'Title' else 'Aptos'
    s.font.size = Pt(size)
    s.font.bold = True
    s.font.color.rgb = RGBColor(20, 20, 20)
    s.paragraph_format.space_before = Pt(11 if name != 'Title' else 0)
    s.paragraph_format.space_after = Pt(5)

def shade(cell, fill):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement('w:shd'); shd.set(qn('w:fill'), fill); tcPr.append(shd)

def set_cell_text(cell, text, bold=False, color=None, size=9):
    cell.text = ''
    p = cell.paragraphs[0]
    p.paragraph_format.space_after = Pt(2)
    r = p.add_run(text); r.bold = bold; r.font.name = 'Aptos'; r.font.size = Pt(size)
    if color: r.font.color.rgb = RGBColor(*color)
    cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER

p = doc.add_paragraph(style='Title'); p.add_run('The Secret Shop')
p = doc.add_paragraph(); p.paragraph_format.space_after = Pt(12)
r = p.add_run('GAME CONCEPT AND LOOP REVIEW'); r.bold = True; r.font.size = Pt(9); r.font.color.rgb = RGBColor(137, 91, 45)

doc.add_heading('Purpose', level=1)
doc.add_paragraph('This summary is for reviewing whether the core gameplay loop of The Secret Shop is engaging, understandable, and worth developing. The game is planned as a 3D, first-person PC experience that combines running a family pawn shop with uncovering and managing a secret black market.')

doc.add_heading('The premise', level=1)
doc.add_paragraph('The player inherits a pawn shop that belonged to their grandfather. At first, the work appears ordinary: meet customers, inspect their possessions, and keep the business running. Clues gradually reveal that the grandfather’s wealth came from a hidden black market dealing in illegal goods and, in the darkest part of its history, human organs. The player must decide what to do with the business and the legacy behind it.')

doc.add_heading('Proposed gameplay loop', level=1)
table = doc.add_table(rows=0, cols=2)
table.alignment = WD_TABLE_ALIGNMENT.CENTER
table.autofit = False
table.columns[0].width = Inches(1.22)
table.columns[1].width = Inches(5.95)
rows = [
    ('1 · Serve', 'Welcome customers into the pawn shop and hear why they need money.'),
    ('2 · Judge', 'Inspect an item, decide what it may be worth, and choose whether to buy it.'),
    ('3 · Manage', 'Sell or hold stock, earn money, and keep the shop operating.'),
    ('4 · Discover', 'Find clues in objects, records, and the shop that reveal the grandfather’s hidden trade.'),
    ('5 · Choose', 'Decide whether to reject, investigate, or take part in black-market offers.'),
    ('6 · Live with it', 'Let those choices affect money, trust, danger, and the story, then face the next day.'),
]
for i, (a,b) in enumerate(rows):
    cells = table.add_row().cells
    cells[0].width = Inches(1.22); cells[1].width = Inches(5.95)
    shade(cells[0], '34261D'); shade(cells[1], 'F3F0EB' if i % 2 == 0 else 'FAF9F7')
    set_cell_text(cells[0], a, True, (242, 228, 208), 9)
    set_cell_text(cells[1], b, False, None, 9)

doc.add_paragraph('The intended rhythm is a normal-looking shop day interrupted by discoveries and morally difficult offers. The black market should grow out of the player’s shop work and investigation so the two sides feel connected.')

doc.add_heading('What exists in the Unity prototype', level=1)
doc.add_paragraph('A basic first-person shop scene has been started with generated 3D geometry, mouse look, WASD movement, running and jumping, an heirloom pocket watch, a grandfather’s ledger, and a concealed back-room door. The ledger clue can reveal the door, and the prototype is intended to support opening and closing it. These are early interaction and atmosphere tests, not a complete shop economy or finished game loop.')

doc.add_heading('Questions for review', level=1)
questions = [
    'Does serving customers and making buying decisions sound satisfying enough to repeat?',
    'What should the player do with an item after accepting it: price it, display it, negotiate a sale, or something else?',
    'How should the shop day connect to the secret market: after-hours access, discreet customer visits, or both?',
    'What makes black-market choices strategically interesting beyond simply earning more money?',
    'How should consequences appear in play: changing customer trust, police attention, danger to people, or story outcomes?',
    'How quickly should the player discover what the grandfather really did?',
]
for q in questions:
    p = doc.add_paragraph(style='List Bullet'); p.paragraph_format.space_after = Pt(3); p.add_run(q)

doc.add_heading('Suggested first playable goal', level=1)
doc.add_paragraph('Build one short in-game day: handle a few pawn offers, make at least one meaningful buy-or-refuse decision, discover the ledger clue, and reach the hidden room. End with a black-market offer that creates a clear choice and a visible consequence. This should test whether the shop routine, discovery, and moral tension reinforce one another.')

p = doc.add_paragraph(); p.paragraph_format.space_before = Pt(10)
r = p.add_run('Review focus  '); r.bold=True; r.font.color.rgb=RGBColor(137,91,45)
p.add_run('Please assess whether this loop sounds fun to repeat, where it feels unclear, and what should be prototyped first.')

doc.core_properties.title = 'The Secret Shop Game Concept and Loop Review'
doc.core_properties.subject = 'Game concept summary for colleague review'
doc.save(OUT)
print(OUT)
