class Solution {
    public double[] medianSlidingWindow(int[] nums, int k) {
        int n = nums.length;
        // Entries are {value, index}. low, the smaller half, is a max-heap; high, the larger half, a min-heap.
        PriorityQueue<long[]> low = new PriorityQueue<>((a, b) -> Long.compare(b[0], a[0]));
        PriorityQueue<long[]> high = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        int[] side = new int[n];  // which heap each index is in: 0 = low, 1 = high
        int lowLive = 0;          // how many numbers of the window are in low
        double[] out = new double[n - k + 1];
        int o = 0;
        for (int i = 0; i < n; i++) {
            long x = nums[i];
            int left = Math.max(0, i - k + 1);  // the window is left..i
            int gone = i - k;                   // the index that just left the window
            if (gone >= 0 && side[gone] == 0) lowLive--;
            // An entry whose index has left the window stays buried until it reaches a top. Drop it there.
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
            int want = (Math.min(i + 1, k) + 1) / 2;  // low holds the extra number of an odd window
            while (true) {
                while (!low.isEmpty() && low.peek()[1] < left) low.poll();
                while (!high.isEmpty() && high.peek()[1] < left) high.poll();
                if (lowLive > want) {
                    long[] entry = low.poll();
                    lowLive--;
                    high.add(entry);
                    int moved = (int) entry[1];
                    side[moved] = 1;
                } else if (lowLive < want) {
                    long[] entry = high.poll();
                    low.add(entry);
                    lowLive++;
                    int moved = (int) entry[1];
                    side[moved] = 0;
                } else {
                    break;
                }
            }
            if (i >= k - 1) {
                double median;
                if (k % 2 == 1) median = low.peek()[0];
                else median = (low.peek()[0] + high.peek()[0]) / 2.0;
                out[o++] = median;
            }
        }
        return out;
    }
}
