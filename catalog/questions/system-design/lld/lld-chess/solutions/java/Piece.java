/** A colour, w or b, and a kind letter. How it moves comes from its kind; it never changes once made. */
record Piece(char color, char kind, Movement movement) {
    private static final int[][] STRAIGHT = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
    private static final int[][] DIAGONAL = {{1, 1}, {1, -1}, {-1, 1}, {-1, -1}};
    private static final int[][] BOTH = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}, {1, 1}, {1, -1}, {-1, 1}, {-1, -1}};
    private static final int[][] JUMPS = {{1, 2}, {2, 1}, {2, -1}, {1, -2}, {-1, -2}, {-2, -1}, {-2, 1}, {-1, 2}};

    Piece(char color, char kind) {
        this(color, kind, movementOf(kind));
    }

    /** A new kind of piece is one more case here. */
    private static Movement movementOf(char kind) {
        return switch (kind) {
            case 'K' -> new Leaper(BOTH);
            case 'Q' -> new Slider(BOTH);
            case 'R' -> new Slider(STRAIGHT);
            case 'B' -> new Slider(DIAGONAL);
            case 'N' -> new Leaper(JUMPS);
            default -> new PawnMoves();
        };
    }

    String code() {
        return "" + color + kind;
    }
}
