using UnityEngine;

public class HPPresenter 
{
    private readonly HPModel Model;
    private readonly HPView View;

    public HPPresenter(HPModel model,HPView view)
    {
        Model = model;
        View = view;

        SetEvents();

        view.UpdateHP(Model.CurrentHP, Model.MaxHP);
    }

    void SetEvents()
    {
        Model.HpUpdate += View.UpdateHP;
    }

    public void ClearEvents()
    {
        Model.HpUpdate -= View.UpdateHP;
    }
}
