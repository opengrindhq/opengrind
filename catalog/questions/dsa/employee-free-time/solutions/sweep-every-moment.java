class Solution {
    public List<List<Integer>> freeTime(int[][] schedule) {
        List<int[]> blocks = new ArrayList<>();
        for (int[] flat : schedule)
            for (int i = 0; i + 1 < flat.length; i += 2)
                blocks.add(new int[]{flat[i], flat[i + 1]});
        List<List<Integer>> gaps = new ArrayList<>();
        if (blocks.isEmpty()) return gaps;
        int lo = Integer.MAX_VALUE, hi = Integer.MIN_VALUE;
        for (int[] block : blocks) {
            lo = Math.min(lo, block[0]);
            hi = Math.max(hi, block[1]);
        }
        // busy[i] marks the unit of time from lo + i to lo + i + 1.
        boolean[] busy = new boolean[hi - lo];
        for (int[] block : blocks) {
            int start = block[0], end = block[1];
            for (int t = start - lo; t < end - lo; t++) busy[t] = true;
        }
        int i = 0;
        while (i < busy.length) {
            if (busy[i]) {
                i++;
                continue;
            }
            int j = i;
            while (j < busy.length && !busy[j]) j++;
            gaps.add(Arrays.asList(lo + i, lo + j));
            i = j;
        }
        return gaps;
    }
}
