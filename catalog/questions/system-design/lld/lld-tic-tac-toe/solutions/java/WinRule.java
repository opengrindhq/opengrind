/** Says who, if anyone, has won after the move just made at this cell. */
interface WinRule {
    /** The winner's mark, or the empty string when the move decides nothing. */
    String winner(Board board, int row, int col, int line, String opponent);
}
