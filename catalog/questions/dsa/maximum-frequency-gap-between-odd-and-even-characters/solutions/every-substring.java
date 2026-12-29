class Solution {
    public int maxDifference(String s, int k) {
        int best = -1000000000;
        int n = s.length();
        for (int start = 0; start < n; start++) {
            int[] counts = new int[5];
            for (int end = start; end < n; end++) {
                counts[s.charAt(end) - '0']++;
                if (end - start + 1 < k) {
                    continue;
                }
                // Every odd-count digit against every even-count digit (a zero count is even).
                for (int a = 0; a < 5; a++) {
                    if (counts[a] % 2 == 1) {
                        for (int b = 0; b < 5; b++) {
                            if (counts[b] % 2 == 0) {
                                best = Math.max(best, counts[a] - counts[b]);
                            }
                        }
                    }
                }
            }
        }
        return best;
    }
}
