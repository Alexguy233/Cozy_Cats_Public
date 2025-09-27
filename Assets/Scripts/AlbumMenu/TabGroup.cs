using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TabGroup : MonoBehaviour
{
    public List<TagButton> tabButtons;
    //Customize
    public Sprite tabIdle;
    public Sprite tabHover;
    public Sprite tabActive;
    public TagButton selectedTab;
    public List<GameObject> pages;
    public void Subscribe(TagButton button)
    {
        if(tabButtons == null)
        {
            tabButtons = new List<TagButton>();
        }

        tabButtons.Add(button);
    }

    public void OnTabEnter(TagButton button)
    {
        ResetTabs();
        if(selectedTab == null || button != selectedTab)
        {
            button.background.sprite = tabHover;
        }
    }

    public void OnTabExit(TagButton button)
    {
        ResetTabs();
    }

    public void OnTabSelected(TagButton button)
    {
        if(selectedTab != null)
        {
            selectedTab.Deselect();
        }

        selectedTab = button;

        selectedTab.Select();

        ResetTabs();
        button.background.sprite = tabActive;
        //Index of the pages must matach with tab
        int index = button.transform.GetSiblingIndex();
        for(int i = 0; i < pages.Count; i++)
        {
            if(i == index)
            {
                pages[i].SetActive(true);
            }
            else
            {
                pages[i].SetActive(false);
            }
        }
    }

    public void ResetTabs()
    {
        foreach(TagButton button in tabButtons)
        {
            //Skip the current selectedTab
            if(selectedTab!=null && button == selectedTab)
            {
                continue;
            }
            button.background.sprite = tabIdle;
        }
    }
}
