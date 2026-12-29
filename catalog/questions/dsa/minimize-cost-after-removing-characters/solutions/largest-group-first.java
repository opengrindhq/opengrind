class Solution {
    public long minCost(String s, int m) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) counts[ch - 'a']++;
        long cost = 0;
        for (int c : counts) cost += (long) c * c;
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int c : counts) if (c > 0) heap.add(c);
        for (int i = 0; i < m && !heap.isEmpty(); i++) {
            int biggest = heap.poll();
            int saving = 2 * biggest - 1;  // one letter fewer in the largest group
            cost -= saving;
            if (biggest > 1) heap.add(biggest - 1);
        }
        return cost;
    }
}
