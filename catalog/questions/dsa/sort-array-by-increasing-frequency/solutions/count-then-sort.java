class Solution {
    public int[] frequencySort(int[] nums) {
        Map<Integer, Integer> count = new HashMap<>();
        for (int v : nums) count.merge(v, 1, Integer::sum);
        // A sort with its own order needs Integer objects, not ints.
        Integer[] ranked = new Integer[nums.length];
        for (int i = 0; i < nums.length; i++) ranked[i] = nums[i];
        // Rarer values first; on equal counts, the larger value first.
        Arrays.sort(ranked, (a, b) -> {
            int countA = count.get(a), countB = count.get(b);
            if (countA != countB) return Integer.compare(countA, countB);
            return Integer.compare(b, a);
        });
        int[] out = new int[nums.length];
        for (int i = 0; i < nums.length; i++) out[i] = ranked[i];
        return out;
    }
}
