class Solution {
    public int[] findDiagonalOrder(int[][] nums) {
        List<List<Integer>> buckets = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            for (int j = 0; j < nums[i].length; j++) {
                int value = nums[i][j];
                int d = i + j;
                if (d == buckets.size()) {
                    buckets.add(new ArrayList<>());
                }
                buckets.get(d).add(value);
            }
        }
        int total = 0;
        for (List<Integer> bucket : buckets) {
            total += bucket.size();
        }
        int[] out = new int[total];
        int p = 0;
        for (List<Integer> bucket : buckets) {
            for (int k = bucket.size() - 1; k >= 0; k--) {
                out[p++] = bucket.get(k);
            }
        }
        return out;
    }
}
