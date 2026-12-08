class Solution {
    public boolean isTransformable(String s, String t) {
        int n = s.length();
        int[] total = new int[10];
        for (int i = 0; i < n; i++) total[s.charAt(i) - '0']++;
        int[][] pos = new int[10][];
        for (int d = 0; d < 10; d++) pos[d] = new int[total[d]];
        int[] filled = new int[10];
        for (int i = 0; i < n; i++) {
            int d = s.charAt(i) - '0';
            pos[d][filled[d]++] = i;
        }
        int[] used = new int[10];
        for (int i = 0; i < t.length(); i++) {
            int d = t.charAt(i) - '0';
            if (used[d] == pos[d].length) return false;
            int p = pos[d][used[d]];
            for (int smaller = 0; smaller < d; smaller++) {
                if (used[smaller] < pos[smaller].length && pos[smaller][used[smaller]] < p) return false;
            }
            used[d]++;
        }
        return true;
    }
}
