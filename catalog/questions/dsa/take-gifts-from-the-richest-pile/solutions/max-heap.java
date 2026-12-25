class Solution {
    public long pickGifts(int[] gifts, int k) {
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());  // the biggest pile is on top
        for (int gift : gifts) heap.add(gift);
        for (int second = 0; second < k; second++) {
            int before = heap.poll();
            int after = (int) Math.sqrt(before);
            heap.add(after);
        }
        long total = 0;
        for (int pile : heap) total += pile;
        return total;
    }
}
