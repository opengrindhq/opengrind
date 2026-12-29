class Solution {
    private int scan(int[] values, int wanted) {
        for (int position = 0; position < values.length; position++) {
            if (values[position] == wanted) return position;
        }
        return values.length; // not there: every value was compared
    }

    public int[] findIntersectionValues(int[] nums1, int[] nums2) {
        int answer1 = 0, answer2 = 0;
        for (int x : nums1) {
            int stop2 = scan(nums2, x);
            if (stop2 < nums2.length) answer1++;
        }
        for (int y : nums2) {
            int stop1 = scan(nums1, y);
            if (stop1 < nums1.length) answer2++;
        }
        return new int[] {answer1, answer2};
    }
}
