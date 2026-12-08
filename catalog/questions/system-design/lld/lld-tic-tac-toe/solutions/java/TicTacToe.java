/** The class the tests call. It only passes calls along to the game. */
class TicTacToe {
    private final Game game = new Game();

    public TicTacToe() {
    }

    public boolean play(int row, int col) {
        return game.play(row, col);
    }

    public String status() {
        return game.status();
    }

    public String turn() {
        return game.turn();
    }

    public String cell(int row, int col) {
        return game.cell(row, col);
    }

    public boolean startGame(int size, int line) {
        return game.start(size, line);
    }

    public boolean setRule(String rule) {
        return game.setRule(rule);
    }
}
