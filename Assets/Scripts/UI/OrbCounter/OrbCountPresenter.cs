using UnityEngine;

public class OrbCountPresenter 
{
    readonly OrbCountModel Model;
    readonly OrbCountView View;

    public OrbCountPresenter(OrbCountModel model, OrbCountView view)
    {
        Model = model;
        View = view;

        SetEvents();

        View.UpdateOrbCount(Model.CurrentOrb,Model.MaxOrb);
    }


    void SetEvents()
    {
        Model.ChangeScore += View.UpdateOrbCount;
    }

    public void ClearEvents()
    {
        Model.ChangeScore -= View.UpdateOrbCount;

    }

}
