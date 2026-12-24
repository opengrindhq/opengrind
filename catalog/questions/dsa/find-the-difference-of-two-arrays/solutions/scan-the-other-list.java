class Solution {
    private int scan(int[] values, int wanted) {
        for (int position = 0; position < values.length; position++) {
            if (values[position] == wanted) return position;
        }
        return values.length; // not there: every value was compared
    }

    public List<List<Integer>> findDifference(int[] nums1, int[] nums2) {
        List<Integer> only1 = new ArrayList<>();
        List<Integer> only2 = new ArrayList<>();
        for (int x : nums1) {
            int stop2 = scan(nums2, x);
            if (stop2 == nums2.length && !only1.contains(x)) only1.add(x);
        }
        for (int y : nums2) {
            int stop1 = scan(nums1, y);
            if (stop1 == nums1.length && !only2.contains(y)) only2.add(y);
        }
        return Arrays.asList(only1, only2);
    }
}
