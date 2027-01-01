class Solution {
    private int n;
    private int[] openBlocks;  // block c of the top row is c, block c of the bottom row is n + c
    private int total;

    private int countGroups(int closed) {
        boolean[] left = new boolean[2 * n];  // open blocks in no group yet
        for (int i = 0; i < total; i++) left[openBlocks[i]] = openBlocks[i] != closed;
        int[] group = new int[total];
        int groups = 0;
        for (int i = 0; i < total; i++) {
            int block = openBlocks[i];
            if (!left[block]) continue;
            left[block] = false;
            int size = 0;
            group[size++] = block;
            for (int j = 0; j < size; j++) {  // group grows as it is read
                int v = group[j];
                int c = v % n;
                int[] near = {v < n ? v + n : v - n, c > 0 ? v - 1 : v, c < n - 1 ? v + 1 : v};
                for (int w : near) {
                    if (left[w]) {
                        left[w] = false;
                        group[size++] = w;
                    }
                }
            }
            groups++;
        }
        return groups;
    }

    public int criticalBlocks(String top, String bottom) {
        n = top.length();
        openBlocks = new int[2 * n];
        total = 0;
        for (int c = 0; c < n; c++) if (top.charAt(c) == '.') openBlocks[total++] = c;
        for (int c = 0; c < n; c++) if (bottom.charAt(c) == '.') openBlocks[total++] = n + c;
        int count = 0;
        for (int i = 0; i < total; i++) {
            int groups = countGroups(openBlocks[i]);
            if (groups == 3) count++;
        }
        return count;
    }
}
