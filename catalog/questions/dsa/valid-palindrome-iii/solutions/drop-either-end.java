class Solution {
    public boolean isKPalindrome(String s, int k) {
        return fits(s, k);
    }

    private boolean fits(String piece, int budget) {
        // An empty piece or a single letter already reads the same both ways.
        int size = piece.length();
        if (size <= 1) return true;
        char first = piece.charAt(0), last = piece.charAt(size - 1);
        // The two ends are partners: both stay, for free.
        if (first == last) return fits(piece.substring(1, size - 1), budget);
        if (budget == 0) return false;
        // The ends can't both stay. Remove the first, or else the last.
        if (fits(piece.substring(1), budget - 1)) return true;
        return fits(piece.substring(0, size - 1), budget - 1);
    }
}
