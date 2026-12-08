class Solution {
    public int minDeletions(String s) {
        int n = s.length();
        int best = 0;
        int[] count = new int[10];
        for (int i = 0; i < n; i++) count[s.charAt(i) - '0']++;
        for (int d = 0; d < 10; d++) best = Math.max(best, count[d]);
        for (int x = 0; x < 10; x++)
            for (int y = x + 1; y < 10; y++) {
                int runs = 0;
                char last = 0;
                for (int i = 0; i < n; i++) {
                    char c = s.charAt(i);
                    int d = c - '0';
                    if ((d == x || d == y) && c != last) {
                        runs++;
                        last = c;
                    }
                }
                best = Math.max(best, runs - runs % 2);
            }
        return n - best;
    }
}
