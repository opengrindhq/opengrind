class Solution {
    // The block as it slides, cut into its smaller half (low) and its larger half (high). Entries are
    // {key, index, version}. low stores negated values, so its largest value is on top.
    private static class Window {
        final int[] nums;
        final PriorityQueue<long[]> low = new PriorityQueue<>((p, q) -> Long.compare(p[0], q[0]));
        final PriorityQueue<long[]> high = new PriorityQueue<>((p, q) -> Long.compare(p[0], q[0]));
        final int[] version, side;         // how often each index was placed, and its half: 0 = low, 1 = high
        final boolean[] inside;            // whether each index is in the block now
        final long[] sizes = new long[2];  // how many numbers of the block are in each half
        final long[] sums = new long[2];   // and what they add up to

        Window(int[] nums) {
            this.nums = nums;
            version = new int[nums.length];
            side = new int[nums.length];
            inside = new boolean[nums.length];
        }

        PriorityQueue<long[]> heapOf(int which) {
            return which == 0 ? low : high;
        }

        // Throws away entries that no longer count, until the top is one that does.
        void clean(int want) {
            PriorityQueue<long[]> heap = heapOf(want);
            while (!heap.isEmpty()) {
                long[] top = heap.peek();
                int idx = (int) top[1];
                if (inside[idx] && side[idx] == want && version[idx] == top[2]) return;
                heap.poll();
            }
        }

        void place(int idx, int want) {
            version[idx]++;
            side[idx] = want;
            long v = nums[idx];
            long key = want == 0 ? -v : v;
            heapOf(want).add(new long[] {key, idx, version[idx]});
            sizes[want]++;
            sums[want] += v;
        }

        // low holds half of the block, rounded up.
        void rebalance() {
            long half = (sizes[0] + sizes[1] + 1) / 2;
            while (sizes[0] > half) {
                clean(0);
                int idx = (int) low.poll()[1];
                sizes[0]--;
                sums[0] -= nums[idx];
                place(idx, 1);
            }
            while (sizes[0] < half) {
                clean(1);
                int idx = (int) high.poll()[1];
                sizes[1]--;
                sums[1] -= nums[idx];
                place(idx, 0);
            }
        }
    }

    public long minMoves(int[] nums, int x, int k) {
        int n = nums.length;
        Window w = new Window(nums);
        // cost[start]: the fewest moves that make the block starting there equal.
        long[] cost = new long[n - x + 1];
        for (int i = 0; i < n; i++) {
            int gone = i - x;  // the index that leaves the block
            w.clean(1);
            w.inside[i] = true;
            // A new value joins the larger half only when it is above the smallest value there.
            boolean upper = !w.high.isEmpty() && nums[i] > w.high.peek()[0];
            w.place(i, upper ? 1 : 0);
            if (gone >= 0) {
                w.inside[gone] = false;
                w.sizes[w.side[gone]]--;
                w.sums[w.side[gone]] -= nums[gone];
            }
            w.rebalance();
            if (i >= x - 1) {
                w.clean(0);
                long median = -w.low.peek()[0];
                long up = median * w.sizes[0] - w.sums[0];    // moves that raise the smaller half
                long down = w.sums[1] - median * w.sizes[1];  // moves that lower the larger half
                cost[i - x + 1] = up + down;
            }
        }

        // best[end]: the fewest moves for the blocks chosen so far, all inside the first `end` numbers.
        final long INF = 1L << 62;
        long[] best = new long[n + 1];
        for (int used = 1; used <= k; used++) {
            long[] cur = new long[n + 1];
            Arrays.fill(cur, INF);
            for (int end = x; end <= n; end++) {
                // Leave number end - 1 out, or end a block there and put the others in front of it.
                cur[end] = Math.min(cur[end - 1], best[end - x] + cost[end - x]);
            }
            best = cur;
        }
        return best[n];
    }
}
