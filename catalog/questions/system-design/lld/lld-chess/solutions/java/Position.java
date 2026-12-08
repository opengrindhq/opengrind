import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/**
 * All the next move depends on: the board, the side to move, the kings and rooks that have never moved,
 * and the square a pawn has just passed over. A move never changes a position; it makes the next one.
 */
record Position(Board board, char mover, Set<Integer> unmoved, int passed) {
    /** The squares a king or rook must still stand on, never having moved, for castling. */
    private static final Map<Integer, String> HOMES = Map.of(0, "wR", 4, "wK", 7, "wR", 56, "bR", 60, "bK", 63, "bR");

    static Position start(Board board, char mover) {
        Set<Integer> unmoved = new HashSet<>();
        for (Map.Entry<Integer, String> home : HOMES.entrySet()) {
            Piece p = board.at(home.getKey());
            if (p != null && p.code().equals(home.getValue())) {
                unmoved.add(home.getKey());
            }
        }
        return new Position(board, mover, unmoved, -1);
    }

    boolean inCheck() {
        return board.attacked(board.kingOf(mover), Board.other(mover));
    }

    List<Move> legalMoves() {
        List<Move> candidates = new ArrayList<>();
        for (int sq = 0; sq < 64; sq++) {
            Piece p = board.at(sq);
            if (p != null && p.color() == mover) {
                for (int t : p.movement().moves(board, sq, mover)) {
                    candidates.add(new Move(sq, t));
                }
            }
        }
        candidates.addAll(castles());
        candidates.addAll(enPassant());
        List<Move> legal = new ArrayList<>();
        for (Move m : candidates) {
            if (!exposesKing(m)) {
                legal.add(m);
            }
        }
        return legal;
    }

    /** Whether this move would leave the mover's own king attacked. */
    boolean exposesKing(Move move) {
        Position next = after(move);
        return next.board.attacked(next.board.kingOf(mover), next.mover);
    }

    List<Move> castles() {
        List<Move> out = new ArrayList<>();
        int row = mover == 'w' ? 0 : 56;
        char enemy = Board.other(mover);
        if (!unmoved.contains(row + 4) || inCheck()) {
            return out;
        }
        // The rook's file, the files that must be empty, the files the king crosses, and where the king lands.
        int[][][] sides = {
            {{7}, {5, 6}, {5, 6}, {6}},
            {{0}, {1, 2, 3}, {3, 2}, {2}},
        };
        for (int[][] side : sides) {
            boolean ok = unmoved.contains(row + side[0][0]);
            for (int f : side[1]) {
                ok = ok && board.at(row + f) == null;
            }
            for (int f : side[2]) {
                ok = ok && !board.attacked(row + f, enemy);
            }
            if (ok) {
                out.add(new Move(row + 4, row + side[3][0], "castle"));
            }
        }
        return out;
    }

    List<Move> enPassant() {
        List<Move> out = new ArrayList<>();
        if (passed == -1) {
            return out;
        }
        for (int sq = 0; sq < 64; sq++) {
            Piece p = board.at(sq);
            if (p != null && p.color() == mover && p.kind() == 'P' && p.movement().attacks(board, sq, mover).contains(passed)) {
                out.add(new Move(sq, passed, "en-passant"));
            }
        }
        return out;
    }

    /** The position once this move is played. A pawn that reaches the last rank becomes a queen. */
    Position after(Move move) {
        Board next = board.copy();
        Piece piece = next.at(move.origin());
        next.put(move.origin(), null);
        if (move.kind().equals("en-passant")) {
            next.put(mover == 'w' ? move.target() - 8 : move.target() + 8, null);
        }
        if (move.kind().equals("castle")) {
            int row = move.origin() - move.origin() % 8;
            boolean kingside = move.target() % 8 == 6;
            int rookFrom = kingside ? row + 7 : row;
            int rookTo = kingside ? row + 5 : row + 3;
            next.put(rookTo, next.at(rookFrom));
            next.put(rookFrom, null);
        }
        if (piece.kind() == 'P' && move.target() / 8 == (mover == 'w' ? 7 : 0)) {
            piece = new Piece(mover, 'Q');
        }
        next.put(move.target(), piece);
        boolean doubleStep = piece.kind() == 'P' && Math.abs(move.target() - move.origin()) == 16;
        Set<Integer> stillUnmoved = new HashSet<>(unmoved);
        stillUnmoved.remove(move.origin());
        stillUnmoved.remove(move.target());
        return new Position(next, Board.other(mover), stillUnmoved, doubleStep ? (move.origin() + move.target()) / 2 : -1);
    }

    /** playing, check, white wins, black wins or stalemate, for the side to move. */
    String status() {
        boolean check = inCheck();
        if (!legalMoves().isEmpty()) {
            return check ? "check" : "playing";
        }
        if (!check) {
            return "stalemate";
        }
        return mover == 'b' ? "white wins" : "black wins";
    }
}
