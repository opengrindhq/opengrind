class Solution {
    public int[] quadraticProbeTable(int n, int[] keys) {
        int[] table = new int[n];
        Arrays.fill(table, -1);
        for (int x : keys) {
            int home = x % n;
            boolean[] tried = new boolean[n];
            for (int i = 0; ; i++) {
                int jump = i * i;
                int slot = (home + jump) % n;
                if (tried[slot]) {
                    break;
                }
                tried[slot] = true;
                if (table[slot] == -1) {
                    table[slot] = x;
                    break;
                }
            }
        }
        return table;
    }
}
