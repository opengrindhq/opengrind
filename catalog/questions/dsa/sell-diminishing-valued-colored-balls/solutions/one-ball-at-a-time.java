class Solution {
    public int maxProfit(int[] inventory, int orders) {
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int count : inventory) heap.add(count);
        long total = 0;
        for (int sale = 0; sale < orders; sale++) {
            int top = heap.poll();
            total += top;
            heap.add(top - 1);
        }
        return (int) (total % 1000000007L);
    }
}
