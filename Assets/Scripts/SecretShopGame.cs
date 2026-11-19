using UnityEngine;

/// <summary>Runs the first-person experience for The Secret Shop.</summary>
public class SecretShopGame : MonoBehaviour
{
    private CharacterController player;
    private Transform playerRoot;
    private Transform cameraRoot;
    [SerializeField] private Transform environmentRoot;
    private float pitch;
    private bool cursorLocked = true;
    private string message = "Welcome to the shop. WASD to move  ·  Mouse to look  ·  E to inspect";
    private float messageUntil;
    private bool noteFound;
    private bool doorOpen;
    private bool enteredBackRoom;
    private bool cellarDoorOpen;
    private bool enteredCellar;
    private GUIStyle titleStyle, eyebrowStyle, bodyStyle, promptStyle, hintStyle;
    private GUIStyle objectiveStyle;
    private Texture2D panelTexture;

    private void Start()
    {
        if (environmentRoot == null) BuildShop();
        BuildPlayer();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>Called by the editor scene builder to save the generated environment into the scene hierarchy.</summary>
    public void BuildEnvironmentForScene()
    {
        if (environmentRoot != null)
        {
            if (Application.isPlaying) Destroy(environmentRoot.gameObject);
            else DestroyImmediate(environmentRoot.gameObject);
            environmentRoot = null;
        }
        BuildShop();
    }

    /// <summary>Expands the saved storeroom without rebuilding the rest of the editable scene.</summary>
    public void ExpandStoreroomLayout()
    {
        if (environmentRoot == null) return;

        foreach (Transform item in environmentRoot)
        {
            switch (item.name)
            {
                case "Storeroom floor": item.localScale = new Vector3(13f, .3f, 13.1f); break;
                case "Storeroom ceiling": item.localScale = new Vector3(13.2f, .2f, 13.1f); break;
                case "Storeroom left wall": item.position = new Vector3(-6.48f, item.position.y, item.position.z); break;
                case "Storeroom right wall": item.position = new Vector3(6.48f, item.position.y, item.position.z); break;
                case "Storeroom rear wall left":
                    item.position = new Vector3(-3.75f, item.position.y, item.position.z);
                    item.localScale = new Vector3(5.5f, 3.9f, .2f);
                    break;
                case "Storeroom rear wall right":
                    item.position = new Vector3(3.75f, item.position.y, item.position.z);
                    item.localScale = new Vector3(5.5f, 3.9f, .2f);
                    break;
                case "Storeroom back trim": item.localScale = new Vector3(12.7f, .32f, .08f); break;
                case "Archive shelf":
                case "Shelf plank":
                case "Ledger box":
                    item.position += Vector3.right * Mathf.Sign(item.position.x) * 1.75f;
                    break;
                case "Old worktable":
                case "Worktable leg":
                case "Old shipping ledger":
                case "Ledger pages":
                    item.position += Vector3.right * .9f;
                    break;
                case "Storage crate":
                case "Crate cross brace":
                case "Crate label":
                    item.position += Vector3.left * 1.7f;
                    break;
            }
        }
    }

    /// <summary>Expands the black-market cellar while preserving the rest of the saved environment.</summary>
    public void ExpandBlackMarketStorage()
    {
        if (environmentRoot == null) return;

        Vector3[] cratePositions =
        {
            new Vector3(-5.3f, -1.05f, 27.25f), new Vector3(-3.8f, -1.05f, 27.25f),
            new Vector3(3.8f, -1.05f, 27.25f), new Vector3(5.3f, -1.05f, 27.25f),
            new Vector3(-4.5f, -1.05f, 29.15f), new Vector3(4.5f, -1.05f, 29.15f)
        };
        int crateIndex = 0;
        int markIndex = 0;
        foreach (Transform item in environmentRoot)
        {
            if (item.name == "Cellar landing")
            {
                item.position = new Vector3(0, -1.58f, 29.1f);
                item.localScale = new Vector3(14f, .22f, 6.5f);
            }
            else if (item.name == "Cellar left wall" || item.name == "Cellar right wall")
            {
                item.position = new Vector3(item.name == "Cellar left wall" ? -7f : 7f, -.05f, 29.1f);
                item.localScale = new Vector3(.18f, 3.3f, 6.5f);
            }
            else if (item.name == "Cellar back wall")
            {
                item.position = new Vector3(0, -.05f, 32.35f);
                item.localScale = new Vector3(14f, 3.3f, .18f);
            }
            else if (item.name == "Cellar ceiling")
            {
                item.position = new Vector3(0, 1.62f, 29.1f);
                item.localScale = new Vector3(14f, .18f, 6.5f);
            }
            else if (item.name == "Black market crate" && crateIndex < cratePositions.Length)
                item.position = cratePositions[crateIndex++];
            else if (item.name == "Black market crate mark" && markIndex < cratePositions.Length)
            {
                Vector3 position = cratePositions[markIndex++];
                item.position = new Vector3(position.x, -1.02f, position.z - .43f);
            }
            else if (item.name.StartsWith("Specimen") || item.name == "Preserved specimen" || item.name == "SPECIMEN VAULT label")
                item.position += new Vector3(-2.95f, 0, 3.3f);
            else if (item.name.StartsWith("Pharmacy") || item.name == "PHARMACY label" || item.name.StartsWith("Medicine") || item.name.StartsWith("Sealed medicine") || item.name == "Packet label")
                item.position += new Vector3(2.95f, 0, 3.3f);
            else if (item.name == "Cellar hanging bulb" || item.name == "Black market storage light")
                item.position = new Vector3(0, item.position.y, 29.6f);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            cursorLocked = !cursorLocked;
            Cursor.lockState = cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !cursorLocked;
        }
        if (!cursorLocked) return;

        float mx = Input.GetAxis("Mouse X") * 1.6f;
        float my = Input.GetAxis("Mouse Y") * 1.6f;
        // Rotate the character and the camera together. Rotating this manager
        // left movement facing one direction while the view faced another.
        playerRoot.Rotate(0, mx, 0);
        pitch = Mathf.Clamp(pitch - my, -78, 78);
        cameraRoot.localRotation = Quaternion.Euler(pitch, 0, 0);

        Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        input = Vector3.ClampMagnitude(input, 1f);
        Vector3 move = playerRoot.TransformDirection(input);
        if (player.isGrounded && move.y < 0) move.y = -1f;
        if (player.isGrounded && Input.GetKeyDown(KeyCode.Space)) move.y = 5.5f;
        move.y += Physics.gravity.y * Time.deltaTime;
        player.Move(move * (Input.GetKey(KeyCode.LeftShift) ? 4.5f : 3.2f) * Time.deltaTime);
        if (doorOpen && playerRoot.position.z > 8f) enteredBackRoom = true;
        if (cellarDoorOpen && playerRoot.position.z > 26f) enteredCellar = true;

        if (Input.GetKeyDown(KeyCode.E)) Interact();
    }

    private void Interact()
    {
        if (!FindTarget(out RaycastHit hit)) return;
        if (hit.collider.CompareTag("Ledger"))
        {
            noteFound = true;
            Show("Night deliveries. Back room. Ask for the old key.\nThe handwriting is Grandfather’s.");
        }
        else if (hit.collider.CompareTag("BackDoor"))
        {
            if (!noteFound) Show("This door is locked. Turn around and find the green ledger on the counter. Face it and press E to read the clue.");
            else if (!doorOpen)
            {
                doorOpen = true;
                hit.collider.transform.parent.localRotation = Quaternion.Euler(0, -90, 0);
                Show("The old key turns. Dust hangs over a hidden storeroom beyond the door.");
            }
            else Show("The storeroom is quiet. Grandfather kept more here than anyone knew.");
        }
        else if (hit.collider.name == "Cellar Door")
        {
            if (!enteredBackRoom) Show("The storeroom must be entered before you can reach this door.");
            else if (!cellarDoorOpen)
            {
                cellarDoorOpen = true;
                hit.collider.transform.parent.localRotation = Quaternion.Euler(0, -90, 0);
                Show("A second lock gives way. Cold air rises from a stairwell leading to the black market storage.");
            }
            else Show("The stairwell is open. Walk down to the storage below.");
        }
        else if (hit.collider.CompareTag("Item")) Show("A brass pocket watch, scratched but still ticking. Someone needed the money badly enough to part with it.");
        else if (hit.collider.CompareTag("Counter")) Show("Years of worn grooves mark the counter. The shop was Grandfather’s whole world—or so you thought.");
    }

    private void Show(string text)
    {
        message = text;
        messageUntil = Time.time + 8;
    }

    private void BuildPlayer()
    {
        var actor = new GameObject("Player");
        playerRoot = actor.transform;
        actor.transform.position = new Vector3(0, 1.05f, -3.5f);
        actor.transform.rotation = Quaternion.Euler(0, 180, 0);
        player = actor.AddComponent<CharacterController>();
        player.height = 1.8f;
        player.radius = 0.32f;
        var cam = new GameObject("First Person Camera");
        cam.transform.SetParent(actor.transform, false);
        cam.transform.localPosition = new Vector3(0, 0.58f, 0);
        cameraRoot = cam.transform;
        cam.AddComponent<Camera>().fieldOfView = 72;
        cam.AddComponent<AudioListener>();
    }

    private void BuildShop()
    {
        if (environmentRoot == null)
        {
            environmentRoot = new GameObject("Environment").transform;
            environmentRoot.SetParent(transform, false);
        }
        Material walnut = Mat(new Color(.22f, .105f, .055f), 0, .25f);
        Material wood = Mat(new Color(.39f, .205f, .105f), 0, .28f);
        Material oak = Mat(new Color(.54f, .34f, .18f), 0, .25f);
        Material plaster = Mat(new Color(.38f, .30f, .22f));
        Material floor = Mat(new Color(.19f, .145f, .105f));
        Material brass = Mat(new Color(.72f, .46f, .16f), .72f, .42f);
        Material teal = Mat(new Color(.025f, .14f, .13f), .12f, .25f);
        Material burgundy = Mat(new Color(.28f, .055f, .04f), 0, .22f);
        Material glass = Mat(new Color(.13f, .20f, .19f), .22f, .7f);

        // A dark, intimate room with a timber floor and continuous architectural trim.
        Cube("Floor", new Vector3(0, -.15f, 1), new Vector3(9, .3f, 12), floor);
        for (int i = 0; i < 18; i++)
        {
            float z = -4.45f + i * .65f;
            Cube("Floorboard", new Vector3(0, .008f, z), new Vector3(8.85f, .018f, .018f), walnut);
        }
        Cube("Ceiling", new Vector3(0, 4.1f, 1), new Vector3(9, .2f, 12), walnut);
        Cube("Left wall", new Vector3(-4.5f, 2, 1), new Vector3(.2f, 4, 12), plaster);
        Cube("Right wall", new Vector3(4.5f, 2, 1), new Vector3(.2f, 4, 12), plaster);
        // Street-facing storefront: wide windows frame a walkable front entrance.
        Cube("Front left wall", new Vector3(-4f, 2f, -5f), new Vector3(1f, 4f, .2f), plaster);
        Cube("Front right wall", new Vector3(4f, 2f, -5f), new Vector3(1f, 4f, .2f), plaster);
        Cube("Window left sill", new Vector3(-2.35f, .42f, -5f), new Vector3(2.3f, .84f, .2f), plaster);
        Cube("Window right sill", new Vector3(2.35f, .42f, -5f), new Vector3(2.3f, .84f, .2f), plaster);
        Cube("Front lintel", new Vector3(0, 3.55f, -5f), new Vector3(7f, .9f, .2f), plaster);
        Cube("Door frame left", new Vector3(-.78f, 1.42f, -5f), new Vector3(.16f, 2.84f, .3f), walnut);
        Cube("Door frame right", new Vector3(.78f, 1.42f, -5f), new Vector3(.16f, 2.84f, .3f), walnut);
        Cube("Door frame top", new Vector3(0, 2.84f, -5f), new Vector3(1.7f, .16f, .3f), walnut);
        Material shopGlass = MakeTransparentGlass(new Color(.45f, .63f, .62f, .16f));
        Cube("Left storefront glass", new Vector3(-2.35f, 2f, -4.99f), new Vector3(2.12f, 2.32f, .035f), shopGlass);
        Cube("Right storefront glass", new Vector3(2.35f, 2f, -4.99f), new Vector3(2.12f, 2.32f, .035f), shopGlass);
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 2.35f;
            Cube("Storefront window jamb", new Vector3(x - side * 1.11f, 2f, -5f), new Vector3(.09f, 2.55f, .26f), walnut);
            Cube("Storefront window jamb", new Vector3(x + side * 1.11f, 2f, -5f), new Vector3(.09f, 2.55f, .26f), walnut);
            Cube("Storefront window header", new Vector3(x, 3.29f, -5f), new Vector3(2.3f, .12f, .26f), walnut);
            Cube("Storefront window divider", new Vector3(x, 1.98f, -5.04f), new Vector3(.07f, 2.42f, .12f), walnut);
        }
        Cube("Rear wall left", new Vector3(-2.75f, 2, 7), new Vector3(3.5f, 4, .2f), plaster);
        Cube("Rear wall right", new Vector3(2.75f, 2, 7), new Vector3(3.5f, 4, .2f), plaster);
        Cube("Rear wall lintel", new Vector3(0, 3.5f, 7), new Vector3(2, 1, .2f), plaster);
        Cube("Left baseboard", new Vector3(-4.37f, .18f, 1), new Vector3(.08f, .36f, 11.8f), walnut);
        Cube("Right baseboard", new Vector3(4.37f, .18f, 1), new Vector3(.08f, .36f, 11.8f), walnut);
        Cube("Left crown molding", new Vector3(-4.37f, 3.82f, 1), new Vector3(.08f, .2f, 11.8f), wood);
        Cube("Right crown molding", new Vector3(4.37f, 3.82f, 1), new Vector3(.08f, .2f, 11.8f), wood);

        // Deeply framed secret door and a small brass key plate.
        // Frame pieces stay at the edges so they never block the open doorway.
        Cube("Door frame left jamb", new Vector3(-.84f, 1.4f, 6.88f), new Vector3(.16f, 2.8f, .16f), walnut);
        Cube("Door frame right jamb", new Vector3(.84f, 1.4f, 6.88f), new Vector3(.16f, 2.8f, .16f), walnut);
        Cube("Door frame header", new Vector3(0, 2.8f, 6.88f), new Vector3(1.84f, .2f, .16f), walnut);
        var door = Cube("Hidden back room door", new Vector3(0, 1.4f, 6.78f), new Vector3(1.55f, 2.7f, .12f), wood);
        door.tag = "BackDoor";
        var pivot = new GameObject("Back door hinge").transform;
        pivot.SetParent(environmentRoot, true);
        pivot.position = new Vector3(-.72f, 0, 6.78f);
        door.transform.SetParent(pivot, true);
        Cube("Door upper panel", new Vector3(0, 2.02f, 6.695f), new Vector3(1.17f, .95f, .035f), walnut).transform.SetParent(door.transform, true);
        Cube("Door lower panel", new Vector3(0, .82f, 6.695f), new Vector3(1.17f, .9f, .035f), walnut).transform.SetParent(door.transform, true);
        Cube("Door plaque", new Vector3(0, 2.94f, 6.69f), new Vector3(.9f, .28f, .04f), brass);
        Cube("Keyhole plate", new Vector3(.57f, 1.38f, 6.60f), new Vector3(.10f, .16f, .035f), brass).transform.SetParent(door.transform, true);
        Sphere("Door knob", new Vector3(.58f, 1.38f, 6.53f), new Vector3(.11f, .11f, .11f), brass).transform.SetParent(door.transform, true);

        // The counter becomes the visual anchor, with inset panels and a polished edge.
        Cube("Counter", new Vector3(0, .55f, 1), new Vector3(4.4f, 1.1f, 1.1f), wood).tag = "Counter";
        Cube("Counter front panel", new Vector3(0, .52f, .435f), new Vector3(4.12f, .78f, .035f), walnut);
        for (int x = -1; x <= 1; x++) Cube("Counter inset", new Vector3(x * 1.31f, .52f, .41f), new Vector3(1.05f, .56f, .035f), oak);
        Cube("Counter top", new Vector3(0, 1.14f, 1), new Vector3(4.62f, .14f, 1.25f), walnut);
        Cube("Counter brass edge", new Vector3(0, 1.205f, .375f), new Vector3(4.55f, .035f, .025f), brass);

        // Side display shelves, stocked with varied silhouettes so the room reads as a shop.
        for (int y = 0; y < 3; y++)
        {
            float shelfY = .9f + y * .85f;
            Cube("Left shelf", new Vector3(-4.18f, shelfY, 1.2f), new Vector3(.45f, .12f, 5.5f), walnut);
            Cube("Right shelf", new Vector3(4.18f, shelfY, 1.2f), new Vector3(.45f, .12f, 5.5f), walnut);
            Cube("Left shelf lip", new Vector3(-3.94f, shelfY + .035f, 1.2f), new Vector3(.045f, .12f, 5.5f), oak);
            Cube("Right shelf lip", new Vector3(3.94f, shelfY + .035f, 1.2f), new Vector3(.045f, .12f, 5.5f), oak);
        }
        Material[] curios = { brass, burgundy, teal, glass, oak };
        for (int side = -1; side <= 1; side += 2)
        {
            for (int row = 0; row < 3; row++)
            {
                float y = 1.12f + row * .85f;
                for (int n = 0; n < 5; n++)
                {
                    float z = -.65f + n * .92f;
                    Material m = curios[(n + row * 2 + (side > 0 ? 1 : 0)) % curios.Length];
                    if ((n + row) % 2 == 0)
                    {
                        Cylinder("Display jar", new Vector3(side * 4.15f, y + .2f, z), new Vector3(.22f, .24f, .22f), m);
                        Sphere("Jar lid", new Vector3(side * 4.15f, y + .45f, z), new Vector3(.16f, .08f, .16f), brass);
                    }
                    else
                    {
                        Cube("Keepsake box", new Vector3(side * 4.15f, y + .14f, z), new Vector3(.25f, .28f, .34f), m);
                        Cube("Box lid", new Vector3(side * 4.15f, y + .30f, z), new Vector3(.29f, .045f, .37f), brass);
                    }
                }
            }
        }

        // Two readable hero objects on the counter: a pocket watch and the hidden ledger.
        Cylinder("Pocket watch", new Vector3(-1.3f, 1.265f, .8f), new Vector3(.28f, .055f, .28f), brass);
        Cube("Watch face", new Vector3(-1.3f, 1.325f, .8f), new Vector3(.20f, .012f, .20f), oak);
        Sphere("Watch winder", new Vector3(-1.3f, 1.33f, .53f), new Vector3(.07f, .08f, .07f), brass);
        var watch = Cube("Watch interaction", new Vector3(-1.3f, 1.27f, .8f), new Vector3(.31f, .12f, .31f), brass);
        watch.GetComponent<Renderer>().enabled = false;
        watch.tag = "Item";
        Cube("Grandfather's ledger", new Vector3(2.5f, 1.25f, 1), new Vector3(.38f, .13f, .5f), teal).tag = "Ledger";
        Cube("Ledger spine", new Vector3(2.30f, 1.27f, 1), new Vector3(.035f, .14f, .5f), burgundy);
        Cube("Ledger clasp", new Vector3(2.5f, 1.33f, .76f), new Vector3(.08f, .025f, .04f), brass);

        // Wall details, a shop sign and warm pools of light.
        Cube("Shop sign backing", new Vector3(0, 3.25f, -4.84f), new Vector3(2.7f, .72f, .12f), walnut);
        Cube("Shop sign inset", new Vector3(0, 3.25f, -4.76f), new Vector3(2.5f, .55f, .025f), burgundy);
        for (int x = -1; x <= 1; x++)
        {
            float px = x * 2.5f;
            Cube("Pendant cord", new Vector3(px, 3.72f, 1), new Vector3(.025f, .55f, .025f), walnut);
            Cylinder("Pendant shade", new Vector3(px, 3.42f, 1), new Vector3(.42f, .12f, .42f), brass);
            Sphere("Pendant bulb", new Vector3(px, 3.30f, 1), new Vector3(.18f, .18f, .18f), Mat(new Color(1f, .68f, .32f), 0, .85f, true));
            var lightObj = new GameObject("Warm pendant light");
            lightObj.transform.SetParent(environmentRoot, true);
            lightObj.transform.position = new Vector3(px, 3.28f, 1);
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Point; light.range = 7.5f; light.intensity = 2.2f;
            light.color = new Color(1f, .69f, .42f);
        }
        // Small picture frames break up the bare side walls.
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 2; i++)
            {
                float z = -2.2f + i * 3.2f;
                Cube("Wall frame", new Vector3(side * 4.37f, 2.95f, z), new Vector3(.07f, .88f, 1.05f), walnut);
                Cube("Old print", new Vector3(side * 4.32f, 2.95f, z), new Vector3(.025f, .70f, .84f), i == 0 ? teal : burgundy);
                Cube("Print highlight", new Vector3(side * 4.30f, 3.02f, z), new Vector3(.015f, .12f, .58f), oak);
            }
        }
        RenderSettings.ambientLight = new Color(.22f, .19f, .16f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.105f, .075f, .05f);
        RenderSettings.fogDensity = .006f;
        BuildStreet(walnut, oak, brass, teal, burgundy);
        BuildBackRoom(walnut, wood, oak, brass, teal, burgundy);
    }

    private void BuildBackRoom(Material walnut, Material wood, Material oak, Material brass, Material teal, Material burgundy)
    {
        Material plaster = Mat(new Color(.24f, .21f, .17f));
        Material floor = Mat(new Color(.13f, .105f, .075f));
        Material shadowWood = Mat(new Color(.095f, .065f, .042f));
        Material paper = Mat(new Color(.58f, .48f, .32f));

        // The floor meets the shop threshold so the player can walk straight through the opened door.
        Cube("Storeroom floor", new Vector3(0, -.15f, 13.6f), new Vector3(13f, .3f, 13.1f), floor);
        Cube("Storeroom ceiling", new Vector3(0, 3.9f, 13.6f), new Vector3(13.2f, .2f, 13.1f), shadowWood);
        Cube("Storeroom left wall", new Vector3(-6.48f, 1.95f, 13.6f), new Vector3(.16f, 3.9f, 13.1f), plaster);
        Cube("Storeroom right wall", new Vector3(6.48f, 1.95f, 13.6f), new Vector3(.16f, 3.9f, 13.1f), plaster);
        // The rear wall hides the cellar entrance behind a second, narrower door.
        Cube("Storeroom rear wall left", new Vector3(-3.75f, 1.95f, 20.15f), new Vector3(5.5f, 3.9f, .2f), plaster);
        Cube("Storeroom rear wall right", new Vector3(3.75f, 1.95f, 20.15f), new Vector3(5.5f, 3.9f, .2f), plaster);
        Cube("Storeroom rear lintel", new Vector3(0, 3.2f, 20.15f), new Vector3(2f, 1.4f, .2f), plaster);
        for (int i = 0; i < 18; i++)
            Cube("Storeroom floor seam", new Vector3(-4.3f + i * .5f, .008f, 13.6f), new Vector3(.018f, .012f, 12.9f), shadowWood);

        // Tall archive shelves leave a clear aisle through the middle of the room.
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 5.2f;
            for (int zIndex = 0; zIndex < 3; zIndex++)
            {
                float z = 10.2f + zIndex * 3.5f;
                Cube("Archive shelf", new Vector3(x, 1.75f, z), new Vector3(1.45f, 3.3f, .16f), walnut);
                for (int level = 0; level < 4; level++)
                {
                    float y = .55f + level * .78f;
                    Cube("Shelf plank", new Vector3(x, y, z), new Vector3(1.55f, .09f, 1.25f), oak);
                    for (int book = 0; book < 4; book++)
                    {
                        float bx = x - .48f + book * .31f;
                        float h = .38f + ((book + level + zIndex) % 3) * .12f;
                        Cube("Ledger box", new Vector3(bx, y + .08f + h * .5f, z), new Vector3(.22f, h, .72f), (book + level) % 2 == 0 ? teal : burgundy);
                    }
                }
            }
        }

        // A scarred worktable and shipping crates make the hidden space feel used.
        Cube("Old worktable", new Vector3(2.5f, 1.05f, 16.7f), new Vector3(2.1f, .14f, 1.25f), wood);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Cube("Worktable leg", new Vector3(2.5f + x * .82f, .5f, 16.7f + z * .42f), new Vector3(.12f, 1f, .12f), walnut);
        Cube("Old shipping ledger", new Vector3(2.35f, 1.15f, 16.7f), new Vector3(.54f, .09f, .68f), burgundy);
        Cube("Ledger pages", new Vector3(2.35f, 1.2f, 16.7f), new Vector3(.48f, .018f, .60f), paper);
        for (int i = 0; i < 4; i++)
        {
            float x = -2.6f + (i % 2) * .9f;
            float z = 14.2f + (i / 2) * 1.0f;
            Cube("Storage crate", new Vector3(x, .48f, z), new Vector3(.78f, .92f, .82f), wood);
            Cube("Crate cross brace", new Vector3(x, .48f, z - .42f), new Vector3(.66f, .075f, .035f), oak).transform.rotation = Quaternion.Euler(0, 0, 35f);
            Cube("Crate label", new Vector3(x, .55f, z - .445f), new Vector3(.27f, .20f, .025f), paper);
        }

        // Low amber lamps lead the eye deeper into the room.
        Material lampGlow = Mat(new Color(1f, .48f, .20f), 0, .8f, true);
        for (int i = 0; i < 2; i++)
        {
            float z = 11.2f + i * 5.5f;
            Sphere("Storeroom lamp", new Vector3(0, 3.35f, z), new Vector3(.18f, .18f, .18f), lampGlow);
            var lamp = new GameObject("Storeroom light");
            lamp.transform.SetParent(environmentRoot, true);
            lamp.transform.position = new Vector3(0, 3.2f, z);
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 7.5f;
            light.intensity = 1.35f;
            light.color = new Color(1f, .55f, .30f);
        }
        Cube("Storeroom back trim", new Vector3(0, .22f, 20.02f), new Vector3(12.7f, .32f, .08f), walnut);
        BuildCellarEntrance(walnut, wood, oak, brass, teal, burgundy, plaster, shadowWood);
    }

    private void BuildCellarEntrance(Material walnut, Material wood, Material oak, Material brass, Material teal, Material burgundy, Material plaster, Material shadowWood)
    {
        // A second door creates a deliberate reveal before the player sees the lower storage.
        Cube("Cellar door left jamb", new Vector3(-.9f, 1.4f, 20.02f), new Vector3(.16f, 2.8f, .18f), walnut);
        Cube("Cellar door right jamb", new Vector3(.9f, 1.4f, 20.02f), new Vector3(.16f, 2.8f, .18f), walnut);
        Cube("Cellar door header", new Vector3(0, 2.8f, 20.02f), new Vector3(1.96f, .18f, .18f), walnut);
        var cellarDoor = Cube("Cellar Door", new Vector3(0, 1.35f, 19.92f), new Vector3(1.65f, 2.65f, .12f), shadowWood);
        var cellarPivot = new GameObject("Cellar door hinge").transform;
        cellarPivot.SetParent(environmentRoot, true);
        cellarPivot.position = new Vector3(.76f, 0, 19.92f);
        cellarDoor.transform.SetParent(cellarPivot, true);
        Cube("Cellar door brace", new Vector3(0, 1.35f, 19.84f), new Vector3(1.28f, .10f, .035f), oak).transform.SetParent(cellarDoor.transform, true);
        Cube("Cellar door brass plate", new Vector3(-.58f, 1.35f, 19.82f), new Vector3(.12f, .18f, .035f), brass).transform.SetParent(cellarDoor.transform, true);

        // The stair treads descend gently enough for the character controller to traverse.
        Material stairStone = Mat(new Color(.19f, .18f, .16f), 0, .15f);
        for (int i = 0; i < 10; i++)
        {
            float topY = -i * .15f;
            float height = 1.5f + topY;
            float z = 20.65f + i * .53f;
            Cube("Cellar stair " + i, new Vector3(0, topY - height * .5f, z), new Vector3(2.3f, height, .54f), stairStone);
        }
        Cube("Stairwell left wall", new Vector3(-1.28f, .75f, 23.3f), new Vector3(.16f, 3.5f, 5.9f), plaster);
        Cube("Stairwell right wall", new Vector3(1.28f, .75f, 23.3f), new Vector3(.16f, 3.5f, 5.9f), plaster);
        Cube("Stairwell ceiling", new Vector3(0, 3.9f, 23.3f), new Vector3(2.7f, .16f, 5.9f), shadowWood);
        Cube("Cellar landing", new Vector3(0, -1.58f, 29.1f), new Vector3(14f, .22f, 6.5f), stairStone);
        Cube("Cellar left wall", new Vector3(-7f, -.05f, 29.1f), new Vector3(.18f, 3.3f, 6.5f), plaster);
        Cube("Cellar right wall", new Vector3(7f, -.05f, 29.1f), new Vector3(.18f, 3.3f, 6.5f), plaster);
        Cube("Cellar back wall", new Vector3(0, -.05f, 32.35f), new Vector3(14f, 3.3f, .18f), plaster);
        Cube("Cellar ceiling", new Vector3(0, 1.62f, 29.1f), new Vector3(14f, .18f, 6.5f), shadowWood);

        // First glimpse of the storage: tagged crates and a single hanging bulb.
        for (int i = 0; i < 6; i++)
        {
            float[] crateX = { -5.3f, -3.8f, 3.8f, 5.3f, -4.5f, 4.5f };
            float[] crateZ = { 27.25f, 27.25f, 27.25f, 27.25f, 29.15f, 29.15f };
            float x = crateX[i];
            float z = crateZ[i];
            Cube("Black market crate", new Vector3(x, -1.05f, z), new Vector3(1.05f, .85f, .84f), i % 2 == 0 ? wood : walnut);
            Cube("Black market crate mark", new Vector3(x, -1.02f, z - .43f), new Vector3(.30f, .18f, .025f), i % 2 == 0 ? teal : burgundy);
        }
        BuildBlackMarketShelves(walnut, wood, oak, teal, burgundy);
        Material bulb = Mat(new Color(1f, .42f, .16f), 0, .85f, true);
        Sphere("Cellar hanging bulb", new Vector3(0, 1.25f, 29.6f), new Vector3(.16f, .16f, .16f), bulb);
        var lightObject = new GameObject("Black market storage light");
        lightObject.transform.SetParent(environmentRoot, true);
        lightObject.transform.position = new Vector3(0, 1.1f, 29.6f);
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 7f;
        light.intensity = 1.4f;
        light.color = new Color(1f, .42f, .18f);
    }

    private void BuildBlackMarketShelves(Material walnut, Material wood, Material oak, Material teal, Material burgundy)
    {
        Material metal = Mat(new Color(.18f, .20f, .19f), .7f, .35f);
        Material label = Mat(new Color(.88f, .68f, .31f), 0, .6f, true);
        Material medicine = Mat(new Color(.16f, .42f, .28f), 0, .5f);
        Material warning = Mat(new Color(.64f, .13f, .08f), 0, .38f);
        Material specimen = Mat(new Color(.52f, .09f, .08f), 0, .5f);
        Material glass = MakeTransparentGlass(new Color(.55f, .82f, .74f, .22f));

        // Two labeled storage runs make the contraband readable at a glance from the stair landing.
        BuildStorageShelf("Specimen shelf", -4.7f, 31.85f, walnut, oak, metal);
        BuildStorageShelf("Pharmacy shelf", 4.7f, 31.85f, walnut, oak, metal);
        WorldLabel("SPECIMEN VAULT", new Vector3(-4.7f, 1.1f, 31.69f), label, .18f);
        WorldLabel("PHARMACY", new Vector3(4.7f, 1.1f, 31.69f), label, .21f);

        // Sealed jars signal preserved human-organ specimens without showing graphic detail.
        for (int level = 0; level < 3; level++)
        {
            float y = -.95f + level * .62f;
            for (int slot = 0; slot < 3; slot++)
            {
                float x = -5.25f + slot * .55f;
                Cylinder("Specimen jar", new Vector3(x, y + .18f, 31.52f), new Vector3(.17f, .24f, .17f), glass);
                Sphere("Preserved specimen", new Vector3(x, y + .17f, 31.52f), new Vector3(.16f, .20f, .12f), specimen);
                Cylinder("Specimen jar lid", new Vector3(x, y + .43f, 31.52f), new Vector3(.18f, .035f, .18f), metal);
            }
        }

        // Bottles and sealed packets occupy the opposite shelf as clearly distinct pharmacy stock.
        for (int level = 0; level < 3; level++)
        {
            float y = -.95f + level * .62f;
            for (int slot = 0; slot < 4; slot++)
            {
                float x = 4f + slot * .45f;
                if (slot % 2 == 0)
                {
                    Cylinder("Medicine bottle", new Vector3(x, y + .18f, 31.52f), new Vector3(.13f, .24f, .13f), medicine);
                    Cylinder("Medicine cap", new Vector3(x, y + .43f, 31.52f), new Vector3(.14f, .04f, .14f), warning);
                }
                else
                {
                    Cube("Sealed medicine packet", new Vector3(x, y + .18f, 31.52f), new Vector3(.25f, .35f, .10f), warning);
                    Cube("Packet label", new Vector3(x, y + .18f, 31.46f), new Vector3(.14f, .13f, .012f), label);
                }
            }
        }
        Cube("Specimen warning strip", new Vector3(-4.7f, -.05f, 31.42f), new Vector3(1.15f, .08f, .025f), burgundy);
        Cube("Pharmacy warning strip", new Vector3(4.7f, -.05f, 31.42f), new Vector3(1.15f, .08f, .025f), teal);
    }

    private void BuildStorageShelf(string name, float x, float z, Material wood, Material oak, Material metal)
    {
        Cube(name + " back", new Vector3(x, -.20f, z), new Vector3(1.5f, 2.65f, .12f), wood);
        for (int level = 0; level < 4; level++)
            Cube(name + " plank", new Vector3(x, -1.35f + level * .62f, z - .22f), new Vector3(1.65f, .08f, .62f), oak);
        Cube(name + " left upright", new Vector3(x - .75f, -.20f, z - .22f), new Vector3(.08f, 2.7f, .08f), metal);
        Cube(name + " right upright", new Vector3(x + .75f, -.20f, z - .22f), new Vector3(.08f, 2.7f, .08f), metal);
    }

    private void WorldLabel(string text, Vector3 position, Material material, float size)
    {
        var labelObject = new GameObject(text + " label");
        labelObject.transform.SetParent(environmentRoot, true);
        labelObject.transform.position = position;
        labelObject.transform.rotation = Quaternion.Euler(0, 180f, 0);
        var textMesh = labelObject.AddComponent<TextMesh>();
        textMesh.text = text;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.characterSize = size;
        textMesh.fontSize = 64;
        textMesh.color = material.color;
        labelObject.GetComponent<MeshRenderer>().material = material;
    }

    private void BuildStreet(Material walnut, Material oak, Material brass, Material teal, Material burgundy)
    {
        Material asphalt = Mat(new Color(.105f, .12f, .13f), 0, .12f);
        Material sidewalk = Mat(new Color(.34f, .31f, .27f), 0, .16f);
        Material curb = Mat(new Color(.48f, .43f, .35f), 0, .18f);
        Material line = Mat(new Color(.78f, .68f, .46f), 0, .2f);
        Material brick = Mat(new Color(.35f, .16f, .12f));
        Material sage = Mat(new Color(.24f, .31f, .28f));
        Material ochre = Mat(new Color(.48f, .32f, .19f));
        Material blueStone = Mat(new Color(.20f, .25f, .30f));
        Material windowGlow = Mat(new Color(.95f, .58f, .25f), 0, .65f, true);
        Material blueWindow = Mat(new Color(.14f, .24f, .30f), .12f, .65f);

        Cube("Front step", new Vector3(0, -.06f, -5.65f), new Vector3(3.2f, .18f, 1.25f), curb);
        Cube("Near sidewalk", new Vector3(0, -.13f, -7.65f), new Vector3(70f, .26f, 3.2f), sidewalk);
        Cube("Near curb", new Vector3(0, -.02f, -9.35f), new Vector3(70f, .3f, .3f), curb);
        Cube("Street asphalt", new Vector3(0, -.18f, -14.5f), new Vector3(70f, .2f, 10f), asphalt);
        Cube("Far curb", new Vector3(0, -.02f, -19.65f), new Vector3(70f, .3f, .3f), curb);
        Cube("Far sidewalk", new Vector3(0, -.13f, -21.3f), new Vector3(70f, .26f, 3f), sidewalk);
        for (int x = -33; x <= 33; x += 6)
        {
            Cube("Sidewalk joint", new Vector3(x, .006f, -7.65f), new Vector3(.025f, .012f, 3.1f), curb);
            Cube("Road center dash", new Vector3(x, -.065f, -14.5f), new Vector3(2.6f, .025f, .12f), line);
        }

        // A row of distinct low-rise shopfronts gives the street a clear horizon and scale.
        Material[] facades = { brick, sage, ochre, blueStone, burgundy, teal };
        float[] widths = { 9f, 10f, 8f, 11f, 9f, 10f };
        float[] heights = { 8f, 10f, 7f, 11f, 8.5f, 9.5f };
        for (int i = 0; i < facades.Length; i++)
        {
            float x = -25f + i * 10f;
            float width = widths[i];
            float height = heights[i];
            Cube("Street building " + i, new Vector3(x, height * .5f, -25.3f), new Vector3(width, height, 5.8f), facades[i]);
            Cube("Building cornice " + i, new Vector3(x, height + .08f, -22.35f), new Vector3(width + .25f, .22f, .2f), walnut);
            Cube("Building shopfront " + i, new Vector3(x, 1.05f, -22.34f), new Vector3(width - .8f, 2.05f, .09f), walnut);
            Cube("Building shop window " + i, new Vector3(x, 1.1f, -22.27f), new Vector3(width - 1.2f, 1.5f, .04f), windowGlow);
            Cube("Building sign " + i, new Vector3(x, 2.45f, -22.25f), new Vector3(width * .62f, .38f, .12f), i % 2 == 0 ? burgundy : teal);
            for (int floor = 0; floor < 2; floor++)
            {
                float y = 4.3f + floor * 2.45f;
                if (y + .8f > height - .35f) continue;
                int count = Mathf.Max(2, Mathf.FloorToInt(width / 2.5f));
                for (int w = 0; w < count; w++)
                {
                    float wx = x - (count - 1) * 1.25f + w * 2.5f;
                    Cube("Upper window frame", new Vector3(wx, y, -22.34f), new Vector3(1.05f, 1.25f, .12f), walnut);
                    Cube("Upper window glass", new Vector3(wx, y, -22.26f), new Vector3(.82f, 1.0f, .035f), (w + floor + i) % 3 == 0 ? windowGlow : blueWindow);
                    Cube("Window crossbar", new Vector3(wx, y, -22.22f), new Vector3(.035f, 1.04f, .035f), oak);
                }
            }
            Cube("Roof vent " + i, new Vector3(x + width * .31f, height + .43f, -24.1f), new Vector3(.55f, .62f, .55f), walnut);
        }

        // Lamps and street trees break up the sidewalk silhouette.
        for (int x = -24; x <= 24; x += 12)
        {
            float z = -9f;
            Cylinder("Streetlamp post", new Vector3(x, 2.4f, z), new Vector3(.10f, 2.4f, .10f), walnut);
            Cube("Streetlamp arm", new Vector3(x + .32f, 4.7f, z), new Vector3(.7f, .08f, .08f), walnut);
            Sphere("Streetlamp globe", new Vector3(x + .62f, 4.57f, z), new Vector3(.22f, .28f, .22f), windowGlow);
            var lamp = new GameObject("Streetlamp glow");
            lamp.transform.SetParent(environmentRoot, true);
            lamp.transform.position = new Vector3(x + .62f, 4.4f, z);
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point; light.range = 8f; light.intensity = 1.15f;
            light.color = new Color(1f, .62f, .32f);
        }
        for (int x = -18; x <= 18; x += 12)
        {
            float z = -8.5f;
            Cylinder("Street tree trunk", new Vector3(x, .95f, z), new Vector3(.28f, .95f, .28f), walnut);
            Sphere("Street tree canopy", new Vector3(x, 2.35f, z), new Vector3(1.25f, 1.6f, 1.25f), Mat(new Color(.16f, .25f, .17f)));
        }
    }

    private static Material MakeTransparentGlass(Color color)
    {
        Material material = Mat(color, .05f, .8f);
        material.SetFloat("_Mode", 3f);
        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.DisableKeyword("_ALPHATEST_ON");
        material.EnableKeyword("_ALPHABLEND_ON");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        material.renderQueue = 3000;
        return material;
    }

    private static Material Mat(Color color, float metallic = 0, float smoothness = .2f, bool emissive = false)
    {
        var material = new Material(Shader.Find("Standard"));
        material.color = color;
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Glossiness", smoothness);
        if (emissive)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 1.8f);
        }
        return material;
    }

    private GameObject Cube(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name; go.transform.position = pos; go.transform.localScale = scale;
        go.transform.SetParent(environmentRoot, true);
        go.GetComponent<Renderer>().material = mat;
        return go;
    }

    private GameObject Sphere(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name; go.transform.position = pos; go.transform.localScale = scale;
        go.transform.SetParent(environmentRoot, true);
        go.GetComponent<Renderer>().material = mat;
        return go;
    }

    private GameObject Cylinder(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name; go.transform.position = pos; go.transform.localScale = scale;
        go.transform.SetParent(environmentRoot, true);
        go.GetComponent<Renderer>().material = mat;
        return go;
    }

    private void InitGui()
    {
        if (panelTexture == null)
        {
            panelTexture = new Texture2D(1, 1);
            panelTexture.SetPixel(0, 0, new Color(.055f, .039f, .03f, .94f));
            panelTexture.Apply();
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, normal = { textColor = new Color(.88f, .69f, .39f) } };
            eyebrowStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, normal = { textColor = new Color(.68f, .49f, .30f) } };
            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, normal = { textColor = new Color(.91f, .86f, .76f) }, wordWrap = true, alignment = TextAnchor.MiddleLeft };
            promptStyle = new GUIStyle(bodyStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 16, fontStyle = FontStyle.Bold, normal = { textColor = new Color(.94f, .76f, .45f) } };
            hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, normal = { textColor = new Color(.78f, .72f, .62f) }, alignment = TextAnchor.MiddleCenter };
            objectiveStyle = new GUIStyle(bodyStyle) { fontSize = 14, wordWrap = true, alignment = TextAnchor.UpperLeft };
        }
    }

    private void OnGUI()
    {
        InitGui();
        float scale = Mathf.Clamp(Screen.height / 900f, .8f, 1.25f);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1));
        float width = Screen.width / scale, height = Screen.height / scale;

        GUI.DrawTexture(new Rect(24, 24, 280, 78), panelTexture);
        GUI.color = new Color(.68f, .37f, .16f); GUI.DrawTexture(new Rect(24, 24, 3, 78), Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(new Rect(42, 32, 245, 17), "INHERITED  /  DAY 01", eyebrowStyle);
        GUI.Label(new Rect(42, 51, 245, 34), "THE SECRET SHOP", titleStyle);

        string objectiveHeading;
        string objective;
        if (enteredCellar)
        {
            objectiveHeading = "STEP 5  /  STORAGE REACHED";
            objective = "You reached the black market storage. Search the marked crates.";
        }
        else if (cellarDoorOpen)
        {
            objectiveHeading = "STEP 5  /  DESCEND";
            objective = "The cellar door is open. Walk down the stairs into the black market storage.";
        }
        else if (enteredBackRoom)
        {
            objectiveHeading = "STEP 4  /  FIND THE CELLAR";
            objective = "Walk to the far end of the storeroom. Face the second door and press E to open it.";
        }
        else if (doorOpen)
        {
            objectiveHeading = "STEP 3  /  ENTER THE ROOM";
            objective = "The door is open. Walk straight through the doorway.";
        }
        else if (noteFound)
        {
            objectiveHeading = "STEP 2  /  OPEN THE DOOR";
            objective = "Turn toward the back wall. Face the back door and press E to unlock it.";
        }
        else
        {
            objectiveHeading = "STEP 1  /  FIND THE CLUE";
            objective = "Turn around. Find the green ledger on the counter, face it, then press E to read it.";
        }
        GUI.DrawTexture(new Rect(24, 112, 320, 106), panelTexture);
        GUI.color = new Color(.68f, .37f, .16f); GUI.DrawTexture(new Rect(24, 112, 3, 106), Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(new Rect(42, 121, 286, 18), objectiveHeading, eyebrowStyle);
        GUI.Label(new Rect(42, 143, 286, 68), objective, objectiveStyle);

        // A restrained four-part reticle keeps the center clear while making focus legible.
        float cx = width * .5f, cy = height * .5f;
        GUI.color = new Color(.94f, .78f, .49f, .9f);
        GUI.DrawTexture(new Rect(cx - 1, cy - 8, 2, 5), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx - 1, cy + 3, 2, 5), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx - 8, cy - 1, 5, 2), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx + 3, cy - 1, 5, 2), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (FindTarget(out RaycastHit hit))
        {
            string action = null;
            if (hit.collider.CompareTag("Item")) action = "[ E ]   Examine pocket watch";
            else if (hit.collider.CompareTag("Ledger")) action = noteFound ? "[ E ]   Read the ledger again" : "[ E ]   Read the green ledger";
            else if (hit.collider.CompareTag("BackDoor"))
                action = !noteFound ? "LOCKED   Find and read the green ledger first" : doorOpen ? "OPEN   Walk through the doorway" : "[ E ]   Unlock and open the back door";
            else if (hit.collider.name == "Cellar Door")
                action = !enteredBackRoom ? "LOCKED   Enter the storeroom first" : cellarDoorOpen ? "OPEN   Walk down the stairs" : "[ E ]   Open the cellar door";
            else if (hit.collider.CompareTag("Counter")) action = "[ E ]   Inspect the counter";
            if (!string.IsNullOrEmpty(action))
            {
                GUI.DrawTexture(new Rect(cx - 170, cy + 28, 340, 42), panelTexture);
                GUI.Label(new Rect(cx - 160, cy + 31, 320, 36), action, promptStyle);
            }
        }

        if (Time.time < messageUntil)
        {
            GUI.DrawTexture(new Rect(cx - 330, height - 144, 660, 100), panelTexture);
            GUI.color = new Color(.68f, .37f, .16f); GUI.DrawTexture(new Rect(cx - 330, height - 144, 3, 100), Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(new Rect(cx - 306, height - 130, 612, 76), message, bodyStyle);
        }

        GUI.DrawTexture(new Rect(cx - 290, height - 42, 580, 26), panelTexture);
        GUI.Label(new Rect(cx - 280, height - 41, 560, 24), "WASD  Move     SHIFT  Run     E  Interact     ESC  Pause", hintStyle);
        if (!cursorLocked)
        {
            GUI.DrawTexture(new Rect(cx - 120, cy + 58, 240, 34), panelTexture);
            GUI.Label(new Rect(cx - 115, cy + 59, 230, 32), "Press ESC to resume", promptStyle);
        }
        GUI.matrix = Matrix4x4.identity;
    }

    private bool FindTarget(out RaycastHit target)
    {
        RaycastHit[] hits = Physics.RaycastAll(cameraRoot.position, cameraRoot.forward, 3.2f);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        for (int i = 0; i < hits.Length; i++)
        {
            Collider collider = hits[i].collider;
            if (collider.CompareTag("Item") || collider.CompareTag("Ledger") || collider.CompareTag("BackDoor") || collider.CompareTag("Counter") || collider.name == "Cellar Door")
            {
                target = hits[i];
                return true;
            }
        }
        target = default;
        return false;
    }
}
