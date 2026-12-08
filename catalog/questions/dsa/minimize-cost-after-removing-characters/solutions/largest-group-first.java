class Solution {
    public long minCost(String s, int m) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) counts[ch - 'a']++;
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int c : counts) if (c > 0) heap.add(c);
        for (int i = 0; i < m && !heap.isEmpty(); i++) {
            int biggest = heap.poll();
            if (biggest > 1) heap.add(biggest - 1);
        }
        long total = 0;
        for (int c : heap) total += (long) c * c;
        return total;
    }
}
