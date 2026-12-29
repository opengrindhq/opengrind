class Solution {
    public int[] findIntersectionValues(int[] nums1, int[] nums2) {
        Set<Integer> inNums1 = new HashSet<>();
        Set<Integer> inNums2 = new HashSet<>();
        for (int value : nums1) inNums1.add(value);
        for (int value : nums2) inNums2.add(value);
        int answer1 = 0, answer2 = 0;
        for (int x : nums1) {
            boolean inSecond = inNums2.contains(x);
            if (inSecond) answer1++;
        }
        for (int y : nums2) {
            boolean inFirst = inNums1.contains(y);
            if (inFirst) answer2++;
        }
        return new int[] {answer1, answer2};
    }
}
