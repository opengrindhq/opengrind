class Solution {
    public int[] intersect(int[] nums1, int[] nums2) {
        Map<Integer, Integer> tally = new HashMap<>(); // value -> copies left
        for (int value : nums1) tally.merge(value, 1, Integer::sum);
        List<Integer> result = new ArrayList<>();
        for (int value : nums2) {
            int left = tally.getOrDefault(value, 0);
            if (left > 0) {
                tally.put(value, left - 1); // this copy is matched
                result.add(value);
            }
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
