class Solution {
    public long minCost(int[] nums, int x) {
        int n = nums.length;
        int[] best = nums.clone(); // cheapest price seen for each kind, with no shifts yet
        int[] arrived = new int[n];
        long unshifted = 0;
        for (int price : best) {
            unshifted += price;
        }
        long answer = unshifted;
        for (int k = 1; k < n; k++) {
            long buying = 0;
            for (int kind = 0; kind < n; kind++) {
                // After k shifts, a kind sits on the chocolate that started k positions before it.
                arrived[kind] = nums[(kind - k + n) % n];
                best[kind] = Math.min(best[kind], arrived[kind]);
                buying += best[kind];
            }
            long shifting = (long) k * x;
            long total = buying + shifting;
            answer = Math.min(answer, total);
        }
        return answer;
    }
}
