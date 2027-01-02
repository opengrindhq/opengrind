class Solution {
    public int earliestSecondToMarkIndices(int[] nums, int[] changeIndices) {
        int m = changeIndices.length;
        for (int limit = 1; limit <= m; limit++) {
            int[] last = lastListings(changeIndices, nums.length, limit);
            boolean fits = workFits(nums, last);
            if (fits) return limit;
        }
        return -1;
    }

    private int[] lastListings(int[] changeIndices, int n, int limit) {
        // last[p] is the latest second up to limit that lists position p, or 0 if none does.
        int[] last = new int[n + 1];
        for (int second = 1; second <= limit; second++) last[changeIndices[second - 1]] = second;
        return last;
    }

    private boolean workFits(int[] nums, int[] last) {
        int n = nums.length;
        List<int[]> marks = new ArrayList<>();
        for (int p = 1; p <= n; p++) {
            if (last[p] == 0) return false;
            marks.add(new int[] {last[p], p});
        }
        marks.sort((a, b) -> a[0] - b[0]);
        long total = 0;
        for (int done = 0; done < n; done++) {
            int markSecond = marks.get(done)[0], position = marks.get(done)[1];
            int need = nums[position - 1];
            total += need;
            // The seconds before this mark, less the ones used by earlier marks.
            int free = markSecond - 1 - done;
            if (total > free) return false;
        }
        return true;
    }
}
