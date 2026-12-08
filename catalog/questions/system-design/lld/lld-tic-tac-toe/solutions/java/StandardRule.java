/** The player who makes a line wins. */
class StandardRule implements WinRule {
    @Override
    public String winner(Board board, int row, int col, int line, String opponent) {
        return board.longestRun(row, col) >= line ? board.markAt(row, col) : "";
    }
}
