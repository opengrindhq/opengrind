class Solution {
    public long sumScores(String s) {
        int n = s.length();
        int[] z = new int[n];
        z[0] = n;  // the whole string matches itself
        long total = n;
        int left = 0, right = 0;  // the box: the match found so far that reaches furthest right
        for (int i = 1; i < n; i++) {
            int known = 0;
            if (i < right) {
                int twin = i - left;  // the same place in the front of s
                int room = right - i;  // letters left in the box
                known = Math.min(room, z[twin]);
            }
            z[i] = known;
            while (i + z[i] < n && s.charAt(z[i]) == s.charAt(i + z[i])) {
                z[i]++;
            }
            if (i + z[i] > right) {
                left = i;
                right = i + z[i];
            }
            total += z[i];
        }
        return total;
    }
}
