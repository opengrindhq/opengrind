class Solution {
    public int punishmentNumber(int n) {
        int total = 0;
        for (int i = 1; i <= n; i++) {
            if (splitsTo(Integer.toString(i * i), i)) total += i * i;
        }
        return total;
    }

    private boolean splitsTo(String digits, int target) {
        int last = digits.length() - 1;
        // Bit k of the mask says whether to cut after digit k; the last digit always ends a piece.
        for (int mask = 0; mask < (1 << last); mask++) {
            int added = 0;
            int piece = 0;
            for (int k = 0; k <= last; k++) {
                piece = piece * 10 + (digits.charAt(k) - '0');
                if (k == last || ((mask >> k) & 1) == 1) {
                    added += piece;
                    piece = 0;
                }
            }
            if (added == target) return true;
        }
        return false;
    }
}
