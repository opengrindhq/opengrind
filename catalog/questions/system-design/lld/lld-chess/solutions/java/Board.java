import java.util.List;

/** 64 squares, each empty or holding a piece. It answers questions about squares, never about whose turn it is. */
class Board {
    private static final String FILES = "abcdefgh";
    private static final String BACK_RANK = "RNBQKBNR";

    private final Piece[] cells;

    Board() {
        cells = new Piece[64];
    }

    private Board(Piece[] cells) {
        this.cells = cells.clone();
    }

    /** The index of a square such as e4, from 0 for a1 to 63 for h8, or -1 if the name is not a square. */
    static int parse(String name) {
        if (name == null || name.length() != 2 || FILES.indexOf(name.charAt(0)) < 0 || name.charAt(1) < '1' || name.charAt(1) > '8') {
            return -1;
        }
        return (name.charAt(1) - '1') * 8 + FILES.indexOf(name.charAt(0));
    }

    static String squareName(int sq) {
        return "" + FILES.charAt(sq % 8) + (sq / 8 + 1);
    }

    static char other(char color) {
        return color == 'w' ? 'b' : 'w';
    }

    static Board standard() {
        Board board = new Board();
        for (int f = 0; f < 8; f++) {
            board.put(f, new Piece('w', BACK_RANK.charAt(f)));
            board.put(8 + f, new Piece('w', 'P'));
            board.put(48 + f, new Piece('b', 'P'));
            board.put(56 + f, new Piece('b', BACK_RANK.charAt(f)));
        }
        return board;
    }

    /**
     * A board from entries such as wKe1, or null when an entry is malformed, a square is used twice,
     * a side has other than one king, or a pawn stands on the first or last rank.
     */
    static Board read(List<String> entries) {
        Board board = new Board();
        int whiteKings = 0;
        int blackKings = 0;
        for (String entry : entries) {
            if (entry.length() != 4 || "wb".indexOf(entry.charAt(0)) < 0 || "KQRBNP".indexOf(entry.charAt(1)) < 0) {
                return null;
            }
            int sq = parse(entry.substring(2));
            if (sq == -1 || board.at(sq) != null) {
                return null;
            }
            if (entry.charAt(1) == 'P' && (sq / 8 == 0 || sq / 8 == 7)) {
                return null;
            }
            board.put(sq, new Piece(entry.charAt(0), entry.charAt(1)));
            if (entry.charAt(1) == 'K') {
                if (entry.charAt(0) == 'w') {
                    whiteKings++;
                } else {
                    blackKings++;
                }
            }
        }
        return whiteKings == 1 && blackKings == 1 ? board : null;
    }

    Piece at(int sq) {
        return cells[sq];
    }

    void put(int sq, Piece piece) {
        cells[sq] = piece;
    }

    Board copy() {
        return new Board(cells);
    }

    int kingOf(char color) {
        for (int sq = 0; sq < 64; sq++) {
            Piece p = cells[sq];
            if (p != null && p.color() == color && p.kind() == 'K') {
                return sq;
            }
        }
        return -1;
    }

    /** Whether any piece of colour by attacks this square. */
    boolean attacked(int sq, char by) {
        for (int s = 0; s < 64; s++) {
            Piece p = cells[s];
            if (p != null && p.color() == by && p.movement().attacks(this, s, by).contains(sq)) {
                return true;
            }
        }
        return false;
    }
}
