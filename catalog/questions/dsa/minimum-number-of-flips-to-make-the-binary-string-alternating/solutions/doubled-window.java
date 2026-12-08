class Solution {
    public int minFlips(String s) {
        int n = s.length();
        // Positions use the parity of the index in the doubled string, so the window is compared
        // with both alternating strings at once: the count and n minus the count.
        int count = 0;
        int best = n;
        for (int k = 0; k < 2 * n; k++) {
            if (s.charAt(k % n) != (char) ('0' + k % 2)) count++;
            if (k >= n && s.charAt(k - n) != (char) ('0' + (k - n) % 2)) count--;
            if (k >= n - 1) best = Math.min(best, Math.min(count, n - count));
        }
        return best;
    }
}
