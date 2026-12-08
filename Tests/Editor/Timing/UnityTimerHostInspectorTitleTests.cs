using Immersive.Foundation.Timing.Unity;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Immersive.Foundation.Tests.Timing
{
    public sealed class UnityTimerHostInspectorTitleTests
    {
        [Test]
        public void AttachedUnityTimerHostUsesItsDesignFacingInspectorTitle()
        {
            var owner = new GameObject("Timer host title probe");

            try
            {
                UnityTimerHost component = owner.AddComponent<UnityTimerHost>();

                Assert.That(ObjectNames.GetInspectorTitle(component), Is.EqualTo("Foundation Timer Updater"));
            }
            finally
            {
                Object.DestroyImmediate(owner);
            }
        }
    }
}
