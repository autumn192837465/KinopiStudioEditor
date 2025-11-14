#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace KinopiStudio.Editor
{
    public static class ComponentUtil
    {
        private static SerializedObject source;

        [MenuItem("CONTEXT/Component/CopySerialized")]
        public static void CopySerializedFromBase(MenuCommand command)
        {
            source = new SerializedObject(command.context);
        }
        
        [MenuItem("CONTEXT/Component/PasteSerialized", true)]
        private static bool ValidatePasteSerializedFromBase(MenuCommand command)
        {
            return source != null;
        }

        [MenuItem("CONTEXT/Component/PasteSerialized")]
        public static void PasteSerializedFromBase(MenuCommand command)
        {
            if (source == null)
            {
                Debug.LogWarning("No component has been copied yet.");
                return;
            }

            SerializedObject dest = new SerializedObject(command.context);
            dest.Update();

            SerializedProperty iterator = source.GetIterator();

            if (iterator.NextVisible(true))
            {
                do
                {
                    if (iterator.propertyPath == "m_Script")
                    {
                        continue;
                    }

                    SerializedProperty destProp = dest.FindProperty(iterator.propertyPath);
                    if (destProp != null && destProp.propertyType == iterator.propertyType)
                    {
                        dest.CopyFromSerializedProperty(iterator);
                    }

                } while (iterator.NextVisible(false));
            }

            dest.ApplyModifiedProperties();
        }
    }
}
#endif