class Solution {
    public int earliestSecondToMarkIndices(int[] nums, int[] changeIndices) {
        int m = changeIndices.length;
        if (!feasible(nums, changeIndices, m)) return -1;
        int low = 1, high = m;
        while (low < high) {
            int middle = (low + high) / 2;
            if (feasible(nums, changeIndices, middle)) {
                high = middle;
            } else {
                low = middle + 1;
            }
        }
        return low;
    }

    private boolean feasible(int[] nums, int[] changeIndices, int limit) {
        int n = nums.length;
        // last[p] is the latest second up to limit that lists position p, or 0 if none does.
        int[] last = new int[n + 1];
        for (int second = 1; second <= limit; second++) last[changeIndices[second - 1]] = second;
        List<int[]> marks = new ArrayList<>();
        for (int p = 1; p <= n; p++) {
            if (last[p] == 0) return false;
            marks.add(new int[] {last[p], p});
        }
        marks.sort((a, b) -> a[0] - b[0]);
        long total = 0;
        for (int done = 0; done < marks.size(); done++) {
            total += nums[marks.get(done)[1] - 1];
            if (total > marks.get(done)[0] - 1 - done) return false;
        }
        return true;
    }
}
