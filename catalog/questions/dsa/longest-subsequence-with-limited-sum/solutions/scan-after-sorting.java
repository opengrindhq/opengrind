class Solution {
    public int[] answerQueries(int[] nums, int[] queries) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int[] lengths = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int limit = queries[i];
            int total = 0;
            int count = 0;
            for (int x : ordered) {
                int nextTotal = total + x;
                if (nextTotal <= limit) {
                    total = nextTotal;
                    count++;
                } else {
                    break; // every number after x is at least as large, so none of them fits
                }
            }
            lengths[i] = count;
        }
        return lengths;
    }
}
