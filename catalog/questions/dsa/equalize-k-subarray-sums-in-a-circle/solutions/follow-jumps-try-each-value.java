class Solution {
    public long makeSubKSumEqual(int[] arr, int k) {
        int n = arr.length;
        boolean[] placed = new boolean[n];
        long total = 0;
        for (int start = 0; start < n; start++) {
            if (placed[start]) {
                continue;
            }
            // Jump k places at a time from start. Every position reached must end up holding one value.
            List<Integer> positions = new ArrayList<>();
            int i = start;
            while (!placed[i]) {
                placed[i] = true;
                positions.add(i);
                i = (i + k) % n;
            }
            int[] values = new int[positions.size()];
            for (int j = 0; j < values.length; j++) {
                values[j] = arr[positions.get(j)];
            }
            // Some value already in the group is a cheapest target, so price each one.
            long best = -1;
            for (int target : values) {
                long cost = 0;
                for (int v : values) {
                    long gap = Math.abs((long) v - target);
                    cost += gap;
                }
                if (best == -1 || cost < best) {
                    best = cost;
                }
            }
            total += best;
        }
        return total;
    }
}
