class Solution {
    public int[] quadraticProbeTable(int n, int[] keys) {
        int[] table = new int[n];
        Arrays.fill(table, -1);
        for (int x : keys) {
            int home = x % n;
            List<Integer> tried = new ArrayList<>();
            for (int i = 0; ; i++) {
                int jump = i * i;
                int slot = (home + jump) % n;
                // Reads the whole list of slots this key has tried.
                if (tried.contains(slot)) {
                    break;
                }
                tried.add(slot);
                if (table[slot] == -1) {
                    table[slot] = x;
                    break;
                }
            }
        }
        return table;
    }
}
