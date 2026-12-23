class Solution {
    public int minFlips(String s) {
        int n = s.length();
        int best = n;
        for (int r = 0; r < n; r++) {
            String t = s.substring(r) + s.substring(0, r);
            // differ is the flips to reach 0101...; every other position differs from 1010...
            int differ = 0;
            for (int i = 0; i < n; i++) {
                if (t.charAt(i) != '0' + i % 2) differ++;
            }
            int other = n - differ;
            best = Math.min(best, Math.min(differ, other));
        }
        return best;
    }
}
