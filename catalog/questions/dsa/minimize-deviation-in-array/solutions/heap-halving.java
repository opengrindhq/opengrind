class Solution {
    public int minimumDeviation(int[] nums) {
        // Double every odd value once. From here on, values can only go down.
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        int low = Integer.MAX_VALUE;
        for (int x : nums) {
            int v = (x % 2 == 1) ? x * 2 : x;
            heap.add(v);
            low = Math.min(low, v);
        }
        int best = Integer.MAX_VALUE;
        while (true) {
            int top = heap.poll();
            best = Math.min(best, top - low);
            if (top % 2 == 1) break;
            top /= 2;
            heap.add(top);
            low = Math.min(low, top);
        }
        return best;
    }
}
