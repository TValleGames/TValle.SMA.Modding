using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.UI.Globals
{
    public class UITextLocalizator : MonoBehaviour
    {
        public static UITextLocalizator instance => m_instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Limpiar()
        {
            m_instance = null;
        }

        static UITextLocalizator m_instance;

        IMainUILocalizador m_localizador;
        private void Awake()
        {
            m_localizador = GetComponent<IMainUILocalizador>();

            if(m_localizador == null)
                throw new ArgumentNullException("m_localizador", "m_localizador null reference.");
            m_instance = this;
        }
        public string GetLocalizedText(string text)
        {
            return m_localizador.GetLocalizedText(text);
        }
    }
    public interface IMainUILocalizador
    {
        public string GetLocalizedText(string text);
    }
}
