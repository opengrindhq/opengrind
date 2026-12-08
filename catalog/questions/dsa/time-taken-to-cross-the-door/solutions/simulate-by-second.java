class Solution {
    public int[] doorCrossingTimes(int[] arrival, int[] state) {
        int n = arrival.length;
        List<Deque<Integer>> queues = new ArrayList<>();
        queues.add(new ArrayDeque<>());
        queues.add(new ArrayDeque<>());
        int[] ans = new int[n];
        int t = 0, i = 0, served = 0;
        int lastDir = 1, lastTime = -2;
        while (served < n) {
            if (queues.get(0).isEmpty() && queues.get(1).isEmpty() && arrival[i] > t) t = arrival[i];
            while (i < n && arrival[i] <= t) {
                queues.get(state[i]).add(i);
                i++;
            }
            int first = (lastTime == t - 1) ? lastDir : 1;
            int d = queues.get(first).isEmpty() ? 1 - first : first;
            ans[queues.get(d).poll()] = t;
            served++;
            lastDir = d;
            lastTime = t;
            t++;
        }
        return ans;
    }
}
