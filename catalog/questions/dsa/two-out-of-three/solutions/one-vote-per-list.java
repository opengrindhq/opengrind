class Solution {
    public int[] twoOutOfThree(int[] nums1, int[] nums2, int[] nums3) {
        Map<Integer, Integer> tally = new HashMap<>();
        for (int[] lst : List.of(nums1, nums2, nums3)) {
            Set<Integer> distinct = new HashSet<>();
            for (int x : lst) distinct.add(x);
            for (int x : distinct) tally.merge(x, 1, Integer::sum);
        }
        List<Integer> result = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : tally.entrySet()) {
            if (entry.getValue() >= 2) result.add(entry.getKey());
        }
        return result.stream().mapToInt(Integer::intValue).toArray();
    }
}
