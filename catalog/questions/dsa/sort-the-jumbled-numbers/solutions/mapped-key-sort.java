class Solution {
    public int[] sortJumbled(int[] mapping, int[] nums) {
        int n = nums.length;
        long[] key = new long[n];
        Integer[] indexes = new Integer[n];
        for (int i = 0; i < n; i++) {
            key[i] = mapped(mapping, nums[i]);
            indexes[i] = i;
        }
        // Arrays.sort on objects is stable, so equal new values keep their input order.
        Arrays.sort(indexes, (a, b) -> Long.compare(key[a], key[b]));
        int[] ordered = new int[n];
        for (int i = 0; i < n; i++) ordered[i] = nums[indexes[i]];
        return ordered;
    }

    private static long mapped(int[] mapping, int x) {
        long value = 0, place = 1;
        do {
            value += (long) mapping[x % 10] * place;
            place *= 10;
            x /= 10;
        } while (x > 0);
        return value;
    }
}
