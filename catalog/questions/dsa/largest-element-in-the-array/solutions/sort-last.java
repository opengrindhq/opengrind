import java.util.Arrays;

class Solution {
    public int largestElement(int[] arr) {
        int[] ordered = arr.clone();  // a copy, so the caller's array keeps its order
        Arrays.sort(ordered);
        int largest = ordered[ordered.length - 1];
        return largest;
    }
}
