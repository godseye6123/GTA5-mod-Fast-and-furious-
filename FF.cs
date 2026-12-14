using System;
using System.Windows.Forms;
using System.Collections.Generic;
using GTA;
using GTA.Math;
using GTA.Native;

public class FFRace : Script
{
    private bool raceStarted = false;
    private int checkpoint = 0;
    private List<Vector3> checkpoints = new List<Vector3>();
    private List<Blip> checkpointBlips = new List<Blip>();
    private List<Vehicle> racers = new List<Vehicle>();
    private int raceTimer = 0;

    public FFRace()
    {
        Tick += OnTick;
        KeyDown += OnKeyDown;

        // FF Race Route - Vinewood to Grove Street
        checkpoints.Add(new Vector3(100, -800, 30));   // Start - Vinewood
        checkpoints.Add(new Vector3(-300, -1000, 30)); // Checkpoint 1
        checkpoints.Add(new Vector3(-700, -500, 30));  // Checkpoint 2
        checkpoints.Add(new Vector3(-100, 0, 70));     // Finish - Downtown
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F8 && !raceStarted)
        {
            StartRace();
        }
    }

    private void StartRace()
    {
        raceStarted = true;
        checkpoint = 0;
        raceTimer = 0;

        Ped player = Game.Player.Character;
        Vector3 startPos = checkpoints[0];

        // Put player in a FF-style car - Dominator GTX (like Dom's)
        Vehicle player
