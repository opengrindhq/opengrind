class Solution {
    public int[] intersection(int[] nums1, int[] nums2) {
        Set<Integer> first = new HashSet<>(); // every value of nums1, once
        for (int x : nums1) first.add(x);
        Set<Integer> common = new HashSet<>(); // a set, so a repeat in nums2 adds nothing
        for (int y : nums2) {
            boolean shared = first.contains(y);
            if (shared) common.add(y);
        }
        int[] answer = new int[common.size()];
        int i = 0;
        for (int y : common) answer[i++] = y;
        return answer;
    }
}
