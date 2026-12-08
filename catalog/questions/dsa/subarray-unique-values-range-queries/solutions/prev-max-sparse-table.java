class Solution {
    public boolean[] allUniqueInRanges(int[] nums, int[][] queries) {
        int n = nums.length;
        int[] prev = new int[n];
        HashMap<Integer, Integer> last = new HashMap<>();
        for (int i = 0; i < n; i++) {
            prev[i] = last.getOrDefault(nums[i], -1);
            last.put(nums[i], i);
        }
        List<int[]> table = new ArrayList<>();
        table.add(prev);
        for (int k = 1; (1 << k) <= n; k++) {
            int half = 1 << (k - 1);
            int[] row = table.get(table.size() - 1);
            int[] next = new int[n - (1 << k) + 1];
            for (int i = 0; i < next.length; i++) next[i] = Math.max(row[i], row[i + half]);
            table.add(next);
        }
        boolean[] res = new boolean[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            int len = r - l + 1;
            int j = 0;
            while ((1 << (j + 1)) <= len) j++;
            int top = Math.max(table.get(j)[l], table.get(j)[r - (1 << j) + 1]);
            res[q] = top < l;
        }
        return res;
    }
}
