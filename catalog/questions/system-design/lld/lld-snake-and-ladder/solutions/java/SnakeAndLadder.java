import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class SnakeAndLadder {
    private final Board board;
    private final Game game;

    public SnakeAndLadder(int size, int players) {
        board = new Board(size);
        game = new Game(board, players);
    }

    public boolean addSnake(int head, int tail) {
        return board.addSnake(head, tail);
    }

    public boolean addLadder(int foot, int top) {
        return board.addLadder(foot, top);
    }

    public int takeTurn(int roll) {
        return squareOf(game.play(List.of(roll)));
    }

    public int position(int player) {
        return squareOf(game.player(player));
    }

    public int currentPlayer() {
        return numberOf(game.current());
    }

    public int winner() {
        return numberOf(game.winner());
    }

    public boolean useDice(int count, int faces) {
        return game.useDice(count, faces);
    }

    public int rollDice(List<Integer> values) {
        return squareOf(game.play(values));
    }

    public boolean setExtraTurn(int total) {
        return game.setExtraTurn(total);
    }

    private static int squareOf(Player player) {
        return player == null ? -1 : player.square;
    }

    private static int numberOf(Player player) {
        return player == null ? 0 : player.number;
    }
}
