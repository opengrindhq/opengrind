class Solution {
    public int maxMatched(int[] g, int[] s) {
        int[] needs = g.clone();
        Arrays.sort(needs);
        boolean[] used = new boolean[s.length];
        int count = 0;
        for (int need : needs) {
            int parity = need % 2;
            int best = -1;
            for (int j = 0; j < s.length; j++) {
                int size = s[j];
                if (!used[j] && size % 2 == parity && size >= need) {
                    if (best == -1 || size < s[best]) best = j;
                }
            }
            if (best != -1) {
                used[best] = true;
                count++;
            }
        }
        return count;
    }
}
