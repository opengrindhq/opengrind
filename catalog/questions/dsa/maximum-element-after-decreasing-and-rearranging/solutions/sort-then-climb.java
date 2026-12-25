class Solution {
    public int maximumElementAfterDecrementingAndRearranging(int[] arr) {
        int[] values = arr.clone();
        Arrays.sort(values);
        int top = 0;
        for (int x : values) {
            int limit = top + 1;
            top = Math.min(x, limit);
        }
        return top;
    }
}
