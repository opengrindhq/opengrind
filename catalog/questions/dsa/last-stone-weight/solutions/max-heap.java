class Solution {
    public int lastStoneWeight(int[] stones) {
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int s : stones) {
            heap.add(s);
        }
        while (heap.size() > 1) {
            int heavier = heap.poll();
            int lighter = heap.poll();
            int leftover = heavier - lighter;
            if (leftover > 0) {
                heap.add(leftover);
            }
        }
        return heap.isEmpty() ? 0 : heap.peek();
    }
}
