class Solution {
    public int[] doorCrossingTimes(int[] arrival, int[] state) {
        int n = arrival.length;
        int[] ans = new int[n];
        Arrays.fill(ans, -1); // -1 until the person has crossed
        int served = 0;
        int lastDir = 1, lastTime = -2;
        int t = 0;
        while (served < n) {
            int previous = t - 1;
            int first = (lastTime == previous) ? lastDir : 1; // the direction the door favours
            List<Integer> waiting = new ArrayList<>();
            List<Integer> sameWay = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (arrival[i] <= t && ans[i] == -1) {
                    waiting.add(i);
                    if (state[i] == first) sameWay.add(i);
                }
            }
            if (!waiting.isEmpty()) {
                int person = sameWay.isEmpty() ? waiting.get(0) : sameWay.get(0);
                ans[person] = t;
                served++;
                lastDir = state[person];
                lastTime = t;
            }
            t++;
        }
        return ans;
    }
}
