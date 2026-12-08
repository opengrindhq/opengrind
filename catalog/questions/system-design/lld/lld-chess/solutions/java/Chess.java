import java.util.List;

/** The class the tests call. It only passes calls along to the game. */
class Chess {
    private final Game game = new Game();

    public Chess() {
    }

    public boolean move(String origin, String target) {
        return game.move(origin, target);
    }

    public List<String> movesFrom(String square) {
        return game.movesFrom(square);
    }

    public String pieceAt(String square) {
        return game.pieceAt(square);
    }

    public String turn() {
        return game.turn();
    }

    public String status() {
        return game.status();
    }

    public boolean setup(List<String> pieces, String toMove) {
        return game.setup(pieces, toMove);
    }

    public boolean agreeDraw() {
        return game.agreeDraw();
    }

    public boolean undo() {
        return game.undo();
    }
}
