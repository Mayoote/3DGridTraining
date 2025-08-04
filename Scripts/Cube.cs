using Godot;
using System;

// Author : Maïtson PIERRE

namespace Com.IsartDigital.ProjectName {
	
	public partial class Cube : Node3D
	{

		[Export] MeshInstance3D cubeMesh;

		// SINE MOVEMENT
		private float amplitude = 3;
		private float ordinaryFrequency = 2f; // number of oscillations (cycles) that occur each second of time.
        private float angularFrequency = Mathf.Pi;
        private float phase = 0;
		private float time = 0;
		private float sineWave;

		public override void _Ready()
		{
		}

		public override void _Process(double pDelta)
		{
			float lDelta = (float)pDelta;

			time += lDelta;

			sineWave = amplitude * Mathf.Sin(angularFrequency * ordinaryFrequency * time + phase);

			Transform3D lSineMovement = cubeMesh.Transform;
			lSineMovement.Origin.Y = sineWave;

			Vector3 lDirection = Vector3.ModelFront;
			float lAngleDegrees = 25f;
			float lAngleRad = Mathf.DegToRad(lAngleDegrees);

			Quaternion lRotate = new Quaternion(lDirection, lAngleRad);
			Basis lRotation = new Basis(lRotate);
			lSineMovement.Basis *= lRotation;
			

			cubeMesh.Transform = lSineMovement;

			GD.Print(lSineMovement.Basis);
		}

		protected override void Dispose(bool pDisposing)
		{

		}
	}
}
