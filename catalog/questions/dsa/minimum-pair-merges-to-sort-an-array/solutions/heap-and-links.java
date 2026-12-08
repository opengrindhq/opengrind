class Solution {
    public int minimumPairRemoval(int[] nums) {
        int n = nums.length;
        long[] values = new long[n];
        for (int i = 0; i < n; i++) values[i] = nums[i];
        int[] prev = new int[n];
        int[] nxt = new int[n];
        boolean[] alive = new boolean[n];
        for (int i = 0; i < n; i++) {
            prev[i] = i - 1;
            nxt[i] = i + 1 < n ? i + 1 : -1;
            alive[i] = true;
        }

        int bad = 0;
        for (int i = 0; i + 1 < n; i++) {
            if (values[i] > values[i + 1]) bad++;
        }
        // Entries are {sum, left index}, so ties go to the leftmost pair.
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) ->
                a[0] != b[0] ? Long.compare(a[0], b[0]) : Long.compare(a[1], b[1]));
        for (int i = 0; i + 1 < n; i++) heap.add(new long[] {values[i] + values[i + 1], i});

        int operations = 0;
        while (bad > 0) {
            long[] top = heap.poll();
            long total = top[0];
            int i = (int) top[1];
            int j = nxt[i];
            if (!alive[i] || j == -1 || values[i] + values[j] != total) continue;
            int p = prev[i];
            int q = nxt[j];
            if (p != -1 && values[p] > values[i]) bad--;
            if (values[i] > values[j]) bad--;
            if (q != -1 && values[j] > values[q]) bad--;
            values[i] = total;
            alive[j] = false;
            nxt[i] = q;
            if (q != -1) prev[q] = i;
            if (p != -1 && values[p] > values[i]) bad++;
            if (q != -1 && values[i] > values[q]) bad++;
            if (p != -1) heap.add(new long[] {values[p] + values[i], p});
            if (q != -1) heap.add(new long[] {values[i] + values[q], i});
            operations++;
        }
        return operations;
    }
}
