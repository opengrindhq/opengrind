class Solution {
    public int[] getFinalState(int[] nums, int k, int multiplier) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        if (multiplier == 1) {
            int[] same = new int[n];
            for (int i = 0; i < n; i++) same[i] = (int) (nums[i] % MOD);
            return same;
        }
        long[] vals = new long[n];
        long biggest = 0;
        for (int i = 0; i < n; i++) {
            vals[i] = nums[i];
            biggest = Math.max(biggest, vals[i]);
        }
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) ->
            a[0] != b[0] ? Long.compare(a[0], b[0]) : Long.compare(a[1], b[1]));
        for (int i = 0; i < n; i++) heap.add(new long[] {vals[i], i});

        // Multiply the smallest while the result stays at most the largest. Values never pass the largest this way.
        long done = 0;
        while (done < k) {
            long[] top = heap.poll();
            long grown = top[0] * multiplier;
            if (grown > biggest) {
                heap.add(top);
                break;
            }
            int i = (int) top[1];
            vals[i] = grown;
            heap.add(new long[] {vals[i], i});
            done++;
        }

        // Now the smallest times the multiplier beats every number, so the rest run in rounds. Each round
        // multiplies every number once, in the order of (value, index) seen here.
        long rest = k - done;
        long rounds = rest / n;
        int extra = (int) (rest % n);
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> vals[a] != vals[b] ? Long.compare(vals[a], vals[b]) : Integer.compare(a, b));
        long[] times = new long[n];
        for (int i = 0; i < n; i++) times[i] = rounds;
        for (int t = 0; t < extra; t++) times[order[t]]++;

        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            result[i] = (int) (vals[i] % MOD * powMod(multiplier, times[i], MOD) % MOD);
        }
        return result;
    }

    private static long powMod(long base, long exp, long mod) {
        long result = 1;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
}
