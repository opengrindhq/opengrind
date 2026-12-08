class Solution {
    public int[] sortJumbled(int[] mapping, int[] nums) {
        int n = nums.length;
        long[] key = new long[n];
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            key[i] = mappedValue(mapping, nums[i]);
            order[i] = i;
        }
        // Arrays.sort on objects is stable, so equal keys keep their input order.
        Arrays.sort(order, (a, b) -> Long.compare(key[a], key[b]));
        int[] out = new int[n];
        for (int i = 0; i < n; i++) out[i] = nums[order[i]];
        return out;
    }

    private static long mappedValue(int[] mapping, int x) {
        long result = 0, place = 1;
        do {
            result += (long) mapping[x % 10] * place;
            place *= 10;
            x /= 10;
        } while (x > 0);
        return result;
    }
}
