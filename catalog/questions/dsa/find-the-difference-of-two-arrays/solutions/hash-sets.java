class Solution {
    public List<List<Integer>> findDifference(int[] nums1, int[] nums2) {
        Set<Integer> first = new HashSet<>(); // each value once
        Set<Integer> second = new HashSet<>();
        for (int x : nums1) first.add(x);
        for (int y : nums2) second.add(y);
        List<Integer> only1 = new ArrayList<>();
        List<Integer> only2 = new ArrayList<>();
        for (int x : first) {
            boolean inSecond = second.contains(x);
            if (!inSecond) only1.add(x);
        }
        for (int y : second) {
            boolean inFirst = first.contains(y);
            if (!inFirst) only2.add(y);
        }
        return Arrays.asList(only1, only2);
    }
}
