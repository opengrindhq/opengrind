class Solution {
    public int[] extremeMedians(int[] nums, int k) {
        int[] s = nums.clone();
        Arrays.sort(s);
        int n = s.length;
        int below = (k - 1) / 2;  // how many chosen values come before the median
        int above = k - 1 - below;  // how many come after it
        int smallest = s[below];
        int largest = s[n - 1 - above];
        return new int[]{largest, smallest};
    }
}
