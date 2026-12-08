class Solution {
    public long minimalKSum(int[] nums, int k) {
        int[] values = Arrays.stream(nums).distinct().sorted().toArray();
        long total = 0, last = 0, need = k;
        for (int x : values) {
            if (need == 0) break;
            // Free numbers between last and x: last + 1 up to x - 1.
            long take = Math.min(x - last - 1, need);
            if (take > 0) {
                total += (2 * last + take + 1) * take / 2;
                need -= take;
            }
            last = x;
        }
        // Whatever is still needed comes right after the largest value.
        total += (2 * last + need + 1) * need / 2;
        return total;
    }
}
