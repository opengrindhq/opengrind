class Solution {
    public List<List<Integer>> topInWindows(int[] nums, int size, int top) {
        List<List<Integer>> result = new ArrayList<>();
        for (int start = 0; start + size <= nums.length; start++) {
            int end = start + size - 1; // the window is start..end
            int[] window = Arrays.copyOfRange(nums, start, end + 1);
            Arrays.sort(window); // smallest first, so read it from the back
            List<Integer> largest = new ArrayList<>();
            for (int place = 0; place < top; place++) largest.add(window[size - 1 - place]);
            result.add(largest);
        }
        return result;
    }
}
