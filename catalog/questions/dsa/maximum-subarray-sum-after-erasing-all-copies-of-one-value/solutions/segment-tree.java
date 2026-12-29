class Solution {
    private static final long NEG = -1000000000000000000L;
    private long[] total, pre, suf, best;
    private int size;

    private void pull(int i) {
        int l = 2 * i, r = l + 1;
        total[i] = total[l] + total[r];
        pre[i] = Math.max(pre[l], total[l] + pre[r]);
        suf[i] = Math.max(suf[r], total[r] + suf[l]);
        long inside = Math.max(best[l], best[r]), crossing = suf[l] + pre[r];
        best[i] = Math.max(inside, crossing);
    }

    private void setLeaf(int i, long value, boolean present) {
        int j = size + i;
        if (present) {
            total[j] = value;
            pre[j] = value;
            suf[j] = value;
            best[j] = value;
        } else {
            total[j] = 0;
            pre[j] = NEG;
            suf[j] = NEG;
            best[j] = NEG;
        }
        for (j /= 2; j >= 1; j /= 2) pull(j);
    }

    public long maxSubarraySum(int[] nums) {
        int n = nums.length;
        size = 1;
        while (size < n) size *= 2;
        total = new long[2 * size];
        pre = new long[2 * size];
        suf = new long[2 * size];
        best = new long[2 * size];
        Arrays.fill(pre, NEG);
        Arrays.fill(suf, NEG);
        Arrays.fill(best, NEG);
        for (int i = 0; i < n; i++) {
            int j = size + i;
            total[j] = nums[i];
            pre[j] = nums[i];
            suf[j] = nums[i];
            best[j] = nums[i];
        }
        for (int i = size - 1; i >= 1; i--) pull(i);
        long answer = best[1];
        Map<Integer, List<Integer>> positions = new HashMap<>();
        for (int i = 0; i < n; i++) {
            positions.computeIfAbsent(nums[i], key -> new ArrayList<>()).add(i);
        }
        for (List<Integer> where : positions.values()) {
            for (int i : where) setLeaf(i, 0, false);
            answer = Math.max(answer, best[1]);
            for (int i : where) setLeaf(i, nums[i], true);
        }
        return answer;
    }
}
