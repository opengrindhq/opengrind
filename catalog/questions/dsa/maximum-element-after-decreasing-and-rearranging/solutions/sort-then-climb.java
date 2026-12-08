class Solution {
    public int maximumElementAfterDecrementingAndRearranging(int[] arr) {
        int[] sorted = arr.clone();
        Arrays.sort(sorted);
        int top = 0;
        for (int x : sorted) {
            top = Math.min(x, top + 1);
        }
        return top;
    }
}
