using System;
using System.Drawing;

namespace FreeProject_Ob54
{
    public enum ParticleType
    {
        Circle, Square, Triangle, Star, Diamond, Cross, Ring, Sparkle,
        Bolt, Flame, Shuriken, Energy, Orb, Shard, Vortex, Plasma, Nova, Comet, Ripple, Pulse,
        Hexagon, Crescent, Arrow, Infinity, Lightning, Drop, Crown, Shield, Skull, Wings
    }

    public class Particle
    {
        public float X, Y, VX, VY, Rotation;
        public int Size, Life, MaxLife;
        public Color Color;
        public ParticleType Type;

        private static Random random = new Random();

        public Particle(float x, float y, Color color, ParticleType type = ParticleType.Circle)
        {
            X = x; Y = y; Color = color; Type = type;
            Size = random.Next(3, 7);
            Life = random.Next(120, 280);
            MaxLife = Life;
            Rotation = (float)(random.NextDouble() * Math.PI * 2);
            float angle = (float)(random.NextDouble() * Math.PI * 2);
            float speed = (float)(random.NextDouble() * 1.8f);
            VX = (float)Math.Cos(angle) * speed;
            VY = (float)Math.Sin(angle) * speed;
        }

        public void Update() { X += VX; Y += VY; Life--; Rotation += 0.04f; }
        public bool IsAlive() { return Life > 0; }
        public float GetOpacity() { return (float)Life / MaxLife; }
    }
}