class Solution {
    public String encodeString(String s) {
        return shortest(s);
    }

    private String shortest(String piece) {
        int size = piece.length();
        String best = piece;
        // Cut the piece in two, and encode each side on its own.
        for (int cut = 1; cut < size; cut++) {
            String left = shortest(piece.substring(0, cut));
            String right = shortest(piece.substring(cut));
            String joined = left + right;
            if (joined.length() < best.length()) best = joined;
        }
        // Write the whole piece as one part, repeated.
        for (int part = 1; part < size; part++) {
            if (size % part == 0 && piece.substring(0, part).repeat(size / part).equals(piece)) {
                String repeated = (size / part) + "[" + shortest(piece.substring(0, part)) + "]";
                if (repeated.length() < best.length()) best = repeated;
            }
        }
        return best;
    }
}
