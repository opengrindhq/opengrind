class Solution {
    public int maximumProduct(int[] nums, int k) {
        final long MOD = 1_000_000_007L;
        PriorityQueue<Long> heap = new PriorityQueue<>();
        for (int x : nums) heap.add((long) x);
        for (int step = 0; step < k; step++) {
            heap.add(heap.poll() + 1);
        }
        long product = 1;
        while (!heap.isEmpty()) {
            product = product * (heap.poll() % MOD) % MOD;
        }
        return (int) product;
    }
}
