class Solution {
    public int minAnagramLength(String s) {
        int n = s.length();
        int[] total = new int[26];
        for (int i = 0; i < n; i++) total[s.charAt(i) - 'a']++;
        // Every piece holds the same letters, so the piece count divides each letter's total.
        int g = 0;
        for (int c : total) g = gcd(g, c);
        // Try the most pieces first: that gives the shortest t, and the first match is the answer.
        for (int pieces = g; pieces >= 1; pieces--) {
            if (g % pieces != 0) continue;
            int length = n / pieces;
            int[] first = new int[26];
            for (int i = 0; i < length; i++) first[s.charAt(i) - 'a']++;
            boolean ok = true;
            for (int start = length; start < n && ok; start += length) {
                int[] cur = new int[26];
                for (int i = start; i < start + length; i++) cur[s.charAt(i) - 'a']++;
                ok = Arrays.equals(cur, first);
            }
            if (ok) return length;
        }
        return n;
    }

    private int gcd(int a, int b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
