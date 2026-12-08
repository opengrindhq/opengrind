/** The player who makes a line loses, so the opponent wins. */
class MisereRule implements WinRule {
    @Override
    public String winner(Board board, int row, int col, int line, String opponent) {
        return board.longestRun(row, col) >= line ? opponent : "";
    }
}
