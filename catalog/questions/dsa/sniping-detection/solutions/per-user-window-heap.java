class Solution {
    public int[][] snipingDetection(int[] user_ids, int[] timestamps, int k, int w) {
        Map<Integer, ArrayDeque<Integer>> windows = new HashMap<>(); // user -> the times of their recent bids
        PriorityQueue<Integer> heap = new PriorityQueue<>(); // users who may qualify, smallest ID in front
        int n = user_ids.length;
        int[][] out = new int[n][2];
        for (int i = 0; i < n; i++) {
            int uid = user_ids[i];
            int t = timestamps[i];
            int cutoff = t - w; // a bid at or before this time no longer counts
            ArrayDeque<Integer> mine = windows.computeIfAbsent(uid, x -> new ArrayDeque<>());
            mine.addLast(t);
            while (!mine.isEmpty() && mine.peekFirst() <= cutoff) mine.pollFirst();
            int qualifies = mine.size() >= k ? 1 : 0;
            if (qualifies == 1) heap.add(uid);
            int smallest = -1;
            while (!heap.isEmpty()) {
                int front = heap.peek();
                ArrayDeque<Integer> times = windows.get(front);
                while (!times.isEmpty() && times.peekFirst() <= cutoff) times.pollFirst();
                int live = times.size();
                if (live >= k) {
                    smallest = front;
                    break;
                }
                heap.poll();
            }
            out[i][0] = qualifies;
            out[i][1] = smallest;
        }
        return out;
    }
}
