class Solution {
    private String s;
    private int n;

    public int palindromePartition(String s, int k) {
        this.s = s;
        this.n = s.length();
        return fewest(0, k);
    }

    // Letters to change to make this piece a palindrome: one for each mirror pair that differs.
    private int changes(String piece) {
        int count = 0;
        int i = 0, j = piece.length() - 1;
        while (i < j) {
            if (piece.charAt(i) != piece.charAt(j)) count += 1;
            i += 1;
            j -= 1;
        }
        return count;
    }

    // Fewest changes to cut s from start into this many pieces, trying every place to end the first one.
    private int fewest(int start, int pieces) {
        if (pieces == 1) return changes(s.substring(start));
        int best = Integer.MAX_VALUE;
        for (int end = start + 1; end <= n - pieces + 1; end++) {
            String piece = s.substring(start, end);
            int price = changes(piece);
            int rest = fewest(end, pieces - 1);
            int total = price + rest;
            best = Math.min(best, total);
        }
        return best;
    }
}
