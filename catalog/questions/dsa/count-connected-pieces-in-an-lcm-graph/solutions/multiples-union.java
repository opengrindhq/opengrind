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
        int[] firstAt = new int[threshold + 1];
        Arrays.fill(firstAt, -1);
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            if (value > threshold) continue;
            for (int m = value; m <= threshold; m += value) {
                if (firstAt[m] < 0) {
                    firstAt[m] = i;
                } else {
                    int a = find(i), b = find(firstAt[m]);
                    if (a != b) parent[a] = b;
                }
            }
        }
        int groups = 0;
        for (int i = 0; i < n; i++)
            if (find(i) == i) groups++;
        return groups;
    }
}
