class Solution {
    public int[][] snipingDetection(int[] user_ids, int[] timestamps, int k, int w) {
        Map<Integer, ArrayDeque<Integer>> windows = new HashMap<>();
        PriorityQueue<Integer> heap = new PriorityQueue<>();
        int n = user_ids.length;
        int[][] out = new int[n][2];
        for (int i = 0; i < n; i++) {
            int uid = user_ids[i];
            int t = timestamps[i];
            ArrayDeque<Integer> dq = windows.computeIfAbsent(uid, x -> new ArrayDeque<>());
            dq.addLast(t);
            while (!dq.isEmpty() && dq.peekFirst() <= t - w) dq.pollFirst();
            if (dq.size() >= k) heap.add(uid);
            int answer = -1;
            while (!heap.isEmpty()) {
                int top = heap.peek();
                ArrayDeque<Integer> d = windows.get(top);
                while (!d.isEmpty() && d.peekFirst() <= t - w) d.pollFirst();
                if (d.size() >= k) {
                    answer = top;
                    break;
                }
                heap.poll();
            }
            out[i][0] = dq.size() >= k ? 1 : 0;
            out[i][1] = answer;
        }
        return out;
    }
}
