class Solution {
    public int maximumGood(int[][] statements) {
        int n = statements.length;
        // Bit j of saysGood[i] is set when person i calls person j good. saysBad works the same way.
        int[] saysGood = new int[n];
        int[] saysBad = new int[n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (statements[i][j] == 1) saysGood[i] |= 1 << j;
                else if (statements[i][j] == 0) saysBad[i] |= 1 << j;
            }
        }
        int best = 0;
        for (int group = 0; group < (1 << n); group++) {
            int size = Integer.bitCount(group);
            if (size <= best) continue;
            boolean ok = true;
            for (int i = 0; i < n && ok; i++) {
                if (((group >> i) & 1) == 1) {
                    // A good person's claims must all hold for this group.
                    int praised = saysGood[i], accused = saysBad[i];
                    int leftOut = praised & ~group;  // called good, but not in the group
                    int letIn = accused & group;  // called bad, but in the group
                    if (leftOut != 0 || letIn != 0) ok = false;
                }
            }
            if (ok) best = size;
        }
        return best;
    }
}
