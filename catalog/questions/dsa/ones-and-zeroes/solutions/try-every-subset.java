class Solution {
    private int best;

    public int findMaxForm(String[] strs, int m, int n) {
        best = 0;
        search(strs, 0, m, n, 0);
        return best;
    }

    private void search(String[] strs, int i, int zerosLeft, int onesLeft, int count) {
        if (i == strs.length) {
            best = Math.max(best, count);
            return;
        }
        // Leave this string out, or take it when it still fits both budgets.
        search(strs, i + 1, zerosLeft, onesLeft, count);
        int zeros = 0;
        String s = strs[i];
        for (int k = 0; k < s.length(); k++) {
            if (s.charAt(k) == '0') zeros++;
        }
        int ones = s.length() - zeros;
        if (zeros <= zerosLeft && ones <= onesLeft) {
            search(strs, i + 1, zerosLeft - zeros, onesLeft - ones, count + 1);
        }
    }
}
