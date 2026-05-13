public class GamePresenter {
    private IGameView _view;
    private GameModel _model;

    public GamePresenter(IGameView view, GameModel model) {
        _view = view;
        _model = model;
    }
    
    public void OnTileClicked(int tileId) {
        // Xử lý logic khi click vào ô ở đây
    }
}