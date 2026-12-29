class Solution {
    public int waysToPartition(int[] nums, int k) {
        int n = nums.length;
        long[] before = sumsBefore(nums);
        List<Integer> working = workingSplits(before);
        int best = working.size();
        for (int i = 0; i < n; i++) {
            int[] changed = nums.clone();
            changed[i] = k;
            long[] after = sumsBefore(changed);
            working = workingSplits(after);
            best = Math.max(best, working.size());
        }
        return best;
    }

    // sums[p] is the sum of the first p elements, so sums[n] is the total.
    private long[] sumsBefore(int[] arr) {
        long[] sums = new long[arr.length + 1];
        for (int p = 0; p < arr.length; p++) {
            sums[p + 1] = sums[p] + arr[p];
        }
        return sums;
    }

    private List<Integer> workingSplits(long[] sums) {
        int n = sums.length - 1;
        List<Integer> working = new ArrayList<>();
        for (int p = 1; p < n; p++) {
            if (2 * sums[p] == sums[n]) {
                working.add(p);
            }
        }
        return working;
    }
}
