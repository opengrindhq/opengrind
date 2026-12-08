class Solution {
    public long countMatchingTriplets(String s) {
        int n = s.length();
        // For a piece starting at m: the letter sets it can have, and how many ends give each set.
        int[][] rightMasks = new int[n][];
        long[][] rightCounts = new long[n][];
        int[] first = new int[26];
        Arrays.fill(first, -1);
        for (int m = n - 1; m >= 1; m--) {
            first[s.charAt(m) - 'a'] = m;
            int[] pos = new int[26];
            int count = 0;
            for (int c = 0; c < 26; c++) {
                if (first[c] >= 0) {
                    pos[count++] = first[c];
                }
            }
            Arrays.sort(pos, 0, count);
            rightMasks[m] = new int[count];
            rightCounts[m] = new long[count];
            int mask = 0;
            for (int t = 0; t < count; t++) {
                mask |= 1 << (s.charAt(pos[t]) - 'a');
                int end = t + 1 < count ? pos[t + 1] : n;
                rightMasks[m][t] = mask;
                rightCounts[m][t] = end - pos[t];
            }
        }
        long total = 0;
        int[] last = new int[26];
        Arrays.fill(last, -1);
        for (int m = 1; m < n; m++) {
            last[s.charAt(m - 1) - 'a'] = m - 1;
            int[] pos = new int[26];
            int count = 0;
            for (int c = 0; c < 26; c++) {
                if (last[c] >= 0) {
                    pos[count++] = last[c];
                }
            }
            Arrays.sort(pos, 0, count);
            int mask = 0;
            for (int a = count - 1; a >= 0; a--) {
                int p = pos[a];
                mask |= 1 << (s.charAt(p) - 'a');
                int before = a > 0 ? pos[a - 1] : -1;
                for (int t = 0; t < rightMasks[m].length; t++) {
                    if (rightMasks[m][t] == mask) {
                        total += (long) (p - before) * rightCounts[m][t];
                    }
                }
            }
        }
        return total;
    }
}
