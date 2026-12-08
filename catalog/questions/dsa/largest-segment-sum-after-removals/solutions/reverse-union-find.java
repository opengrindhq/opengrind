class Solution {
    private int[] parent;

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public long[] maximumSegmentSum(int[] nums, int[] removeQueries) {
        int n = nums.length;
        parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        long[] total = new long[n];  // the sum of a group, kept at its root
        boolean[] present = new boolean[n];
        long[] answer = new long[n];
        long best = 0;
        for (int i = n - 1; i >= 0; i--) {
            // The present elements are exactly the ones removed after query i.
            answer[i] = best;
            int j = removeQueries[i];
            present[j] = true;
            total[j] = nums[j];
            best = Math.max(best, total[j]);
            int[] neighbours = {j - 1, j + 1};
            for (int k : neighbours) {
                if (k >= 0 && k < n && present[k]) {
                    int a = find(j), b = find(k);
                    if (a != b) {
                        long merged = total[a] + total[b];
                        parent[a] = b;
                        total[b] = merged;
                        best = Math.max(best, merged);
                    }
                }
            }
        }
        return answer;
    }
}
