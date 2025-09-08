using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace LabHavenInteractive.Addressables
{
    [CreateAssetMenu(menuName = "Addressables/AddressableEnvironmentSettings", fileName = "AddressableEnvironmentSettings")]
    public partial class AddressableEnvironmentSettings : ScriptableObject
    {
        static AddressableEnvironmentSettings _Instance;
        public static AddressableEnvironmentSettings Instance
        {
            get
            {
                _Instance ??= Resources.Load<AddressableEnvironmentSettings>("AddressableEnvironmentSettings");
                return _Instance;
            }
        }

        public enum ProfileType { Local, Remote }
        const string EnvironmentNameKey = "EnvironmentName";

        [System.Serializable]
        public class EnvironmentData
        {
            public enum EnvironmentType { Dev, QA, Production }

            [System.Serializable]
            public class BucketData
            {
                public BuildTarget buildTarget;
                public string id;
            }

            public EnvironmentType environmentType;
            public string id;
            public List<BucketData> buckets;
        }

        public ProfileType profile;
        public EnvironmentData.EnvironmentType buildEnvironment;
        public List<EnvironmentData> environments;
        public bool useOverrideLoadPath;
        [TextArea(3, 10)] public string overrideLoadPath;
    }
}