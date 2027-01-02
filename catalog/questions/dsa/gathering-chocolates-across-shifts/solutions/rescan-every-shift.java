class Solution {
    public long minCost(int[] nums, int x) {
        int n = nums.length;
        long answer = -1;
        for (int k = 0; k < n; k++) {
            int[] cheapest = new int[n];
            long buying = 0;
            for (int kind = 0; kind < n; kind++) {
                // Every price this kind has had during shifts 0 to k.
                int price = nums[kind];
                for (int t = 1; t <= k; t++) {
                    price = Math.min(price, nums[(kind - t + n) % n]);
                }
                cheapest[kind] = price;
                buying += price;
            }
            long shifting = (long) k * x;
            long total = buying + shifting;
            if (answer == -1 || total < answer) {
                answer = total;
            }
        }
        return answer;
    }
}
