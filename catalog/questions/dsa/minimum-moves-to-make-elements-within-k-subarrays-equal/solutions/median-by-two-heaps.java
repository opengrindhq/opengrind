class Solution {
    // The sliding state: each block value sits in the lower heap (stored negated, so its top is the largest
    // low value) or the upper heap. Entries are {key, index, version}; a stale entry is skipped when it surfaces.
    private static class Window {
        final int[] nums;
        final PriorityQueue<long[]> low = new PriorityQueue<>((p, q) -> Long.compare(p[0], q[0]));
        final PriorityQueue<long[]> high = new PriorityQueue<>((p, q) -> Long.compare(p[0], q[0]));
        final int[] version, side;
        final boolean[] inside;
        final long[] sizes = new long[2];
        final long[] sums = new long[2];

        Window(int[] nums) {
            this.nums = nums;
            version = new int[nums.length];
            side = new int[nums.length];
            inside = new boolean[nums.length];
        }

        PriorityQueue<long[]> heapOf(int which) {
            return which == 0 ? low : high;
        }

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
        long[] cost = new long[n - x + 1];
        for (int i = 0; i < n; i++) {
            w.clean(1);
            w.inside[i] = true;
            // A new value joins the upper half only when it is above the smallest value there.
            boolean upper = !w.high.isEmpty() && nums[i] > w.high.peek()[0];
            w.place(i, upper ? 1 : 0);
            if (i >= x) {
                int j = i - x;
                w.inside[j] = false;
                w.sizes[w.side[j]]--;
                w.sums[w.side[j]] -= nums[j];
            }
            w.rebalance();
            if (i >= x - 1) {
                w.clean(0);
                long median = -w.low.peek()[0];
                cost[i - x + 1] = (median * w.sizes[0] - w.sums[0]) + (w.sums[1] - median * w.sizes[1]);
            }
        }
        final long INF = 1L << 62;
        long[] best = new long[n + 1];
        for (int t = 0; t < k; t++) {
            long[] cur = new long[n + 1];
            long run = INF;
            for (int i = 0; i <= n; i++) {
                if (i >= x) run = Math.min(run, best[i - x] + cost[i - x]);
                cur[i] = run;
            }
            best = cur;
        }
        return best[n];
    }
}
