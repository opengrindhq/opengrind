class Solution {
    private int[] parent;

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public int countComponents(int[] nums, int threshold) {
        int n = nums.length;
        parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        // firstAt[m]: the first index whose value divides m, or -1 while there is none.
        int[] firstAt = new int[threshold + 1];
        Arrays.fill(firstAt, -1);
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            if (value > threshold) continue;
            for (int m = value; m <= threshold; m += value) {
                int first = firstAt[m];
                if (first < 0) {
                    firstAt[m] = i;
                } else {
                    int rootI = find(i), rootFirst = find(first);
                    if (rootI != rootFirst) parent[rootI] = rootFirst;
                }
            }
        }
        int groups = 0;
        for (int i = 0; i < n; i++)
            if (find(i) == i) groups++;
        return groups;
    }
}
