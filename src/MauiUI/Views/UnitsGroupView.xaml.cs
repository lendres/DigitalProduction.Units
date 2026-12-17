using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using DigitalProduction.Maui.Controls;
using DigitalProduction.Units;

namespace DigitalProduction.Units.Maui;

[XamlCompilation(XamlCompilationOptions.Compile)]
public partial class UnitsGroupView : DigitalProductionMainPage
{
	#region Fields

	private readonly UnitsGroupViewModel _viewModel;

	#endregion

	#region Construction

	public UnitsGroupView(UnitsGroupViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = viewModel;
	}

	#endregion

	#region Event Handlers
	
	async void OnNew(object sender, EventArgs eventArgs)
	{
		UnitEntryViewModel  viewModel	= new(_viewModel.UnitGroup!, _viewModel.UnitConverter!);
		UnitEntryView       view		= new(viewModel);
		var				result		= await Shell.Current.ShowPopupAsync<bool>(view, new PopupOptions { CanBeDismissedByTappingOutsideOfPopup = false, Shape = null, Shadow = null });

		if (!result.WasDismissedByTappingOutsideOfPopup && result.Result)
		{
			_viewModel.Insert(viewModel.UnitEntry);
		}
	}

	async void OnEdit(object sender, EventArgs eventArgs)
	{
		UnitEntry			unitEntry	= new(_viewModel.SelectedItem!);
		UnitEntryViewModel  viewModel	= new(unitEntry, _viewModel.UnitGroup!, _viewModel.UnitConverter!);
		UnitEntryView       view		= new(viewModel);
		var				result		= await Shell.Current.ShowPopupAsync<bool>(view, new PopupOptions { CanBeDismissedByTappingOutsideOfPopup = false, Shape = null, Shadow = null });

		if (!result.WasDismissedByTappingOutsideOfPopup && result.Result)
		{
			_viewModel.ReplaceSelected(viewModel.UnitEntry);
		}
	}

	async void OnDelete(object sender, EventArgs eventArgs)
	{
		bool result = await DisplayAlertAsync("Delete", "Delete the selected item, do you wish to continue?", "Yes", "No");

		if (result)
		{
			_viewModel.Delete();
		}
	}

	void OnNavigateBack(object sender, EventArgs eventArgs)
	{
		Shell.Current.GoToAsync("../");
	}

	#endregion
}