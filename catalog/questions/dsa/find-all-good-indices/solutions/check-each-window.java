class Solution {
    public int[] goodIndices(int[] nums, int k) {
        int n = nums.length;
        List<Integer> out = new ArrayList<>();
        for (int i = k; i < n - k; i++) {
            // The k values before i: no value may be higher than the one before it.
            boolean leftOk = true;
            for (int p = i - k + 1; p < i; p++) {
                if (nums[p - 1] < nums[p]) {
                    leftOk = false;
                    break;
                }
            }
            // The k values after i: no value may be lower than the one before it.
            boolean rightOk = true;
            for (int q = i + 2; q <= i + k; q++) {
                if (nums[q - 1] > nums[q]) {
                    rightOk = false;
                    break;
                }
            }
            if (leftOk && rightOk) out.add(i);
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }
}
