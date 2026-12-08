class Solution {
    public int[] frequencySort(int[] nums) {
        Map<Integer, Integer> count = new HashMap<>();
        for (int v : nums) count.merge(v, 1, Integer::sum);
        Integer[] boxed = new Integer[nums.length];
        for (int i = 0; i < nums.length; i++) boxed[i] = nums[i];
        Arrays.sort(boxed, (a, b) -> {
            int ca = count.get(a), cb = count.get(b);
            if (ca != cb) return Integer.compare(ca, cb);
            return Integer.compare(b, a);
        });
        int[] out = new int[nums.length];
        for (int i = 0; i < nums.length; i++) out[i] = boxed[i];
        return out;
    }
}
