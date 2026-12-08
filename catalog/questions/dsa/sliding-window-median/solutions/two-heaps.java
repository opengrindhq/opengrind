class Solution {
    public double[] medianSlidingWindow(int[] nums, int k) {
        int n = nums.length;
        // Entries are {value, index}. low is a max-heap on value, high a min-heap on value.
        PriorityQueue<long[]> low = new PriorityQueue<>((a, b) -> Long.compare(b[0], a[0]));
        PriorityQueue<long[]> high = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        int[] side = new int[n];
        int lowLive = 0;
        double[] out = new double[n - k + 1];
        int o = 0;
        for (int i = 0; i < n; i++) {
            long x = nums[i];
            int left = i - k + 1;
            if (i >= k && side[i - k] == 0) lowLive--;
            while (!low.isEmpty() && low.peek()[1] < left) low.poll();
            while (!high.isEmpty() && high.peek()[1] < left) high.poll();
            if (lowLive > 0 && x <= low.peek()[0]) {
                low.add(new long[]{x, i});
                side[i] = 0;
                lowLive++;
            } else {
                high.add(new long[]{x, i});
                side[i] = 1;
            }
            int want = (Math.min(i + 1, k) + 1) / 2;
            while (true) {
                while (!low.isEmpty() && low.peek()[1] < left) low.poll();
                while (!high.isEmpty() && high.peek()[1] < left) high.poll();
                if (lowLive > want) {
                    long[] e = low.poll();
                    lowLive--;
                    high.add(e);
                    side[(int) e[1]] = 1;
                } else if (lowLive < want) {
                    long[] e = high.poll();
                    low.add(e);
                    lowLive++;
                    side[(int) e[1]] = 0;
                } else {
                    break;
                }
            }
            if (i >= k - 1) {
                if (k % 2 == 1) out[o++] = low.peek()[0];
                else out[o++] = (low.peek()[0] + high.peek()[0]) / 2.0;
            }
        }
        return out;
    }
}
