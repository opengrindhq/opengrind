class Solution {
    public long pickGifts(int[] gifts, int k) {
        PriorityQueue<Long> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int gift : gifts) {
            heap.add((long) gift);
        }
        for (int step = 0; step < k; step++) {
            long top = heap.poll();
            heap.add((long) Math.sqrt((double) top));
        }
        long total = 0;
        for (long pile : heap) {
            total += pile;
        }
        return total;
    }
}
