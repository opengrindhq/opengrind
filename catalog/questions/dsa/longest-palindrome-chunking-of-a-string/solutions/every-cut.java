class Solution {
    public int longestDecomposition(String text) {
        return mostPieces(text);
    }

    private int mostPieces(String rest) {
        int length = rest.length();
        if (length == 0) {
            return 0;
        }
        int best = 1;  // keep the rest whole
        for (int size = 1; size <= length / 2; size++) {
            String first = rest.substring(0, size);
            String last = rest.substring(length - size);
            if (first.equals(last)) {
                String middle = rest.substring(size, length - size);
                int inside = mostPieces(middle);
                int pieces = inside + 2;
                best = Math.max(best, pieces);
            }
        }
        return best;
    }
}
