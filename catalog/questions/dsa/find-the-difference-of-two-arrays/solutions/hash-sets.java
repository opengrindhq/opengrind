class Solution {
    public List<List<Integer>> findDifference(int[] nums1, int[] nums2) {
        Set<Integer> a = new HashSet<>();
        Set<Integer> b = new HashSet<>();
        for (int x : nums1) a.add(x);
        for (int x : nums2) b.add(x);
        List<Integer> only1 = new ArrayList<>();
        List<Integer> only2 = new ArrayList<>();
        for (int x : a) {
            if (!b.contains(x)) only1.add(x);
        }
        for (int x : b) {
            if (!a.contains(x)) only2.add(x);
        }
        return Arrays.asList(only1, only2);
    }
}
