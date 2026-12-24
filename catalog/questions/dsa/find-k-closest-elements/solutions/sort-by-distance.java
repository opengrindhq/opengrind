import java.util.Arrays;

class Solution {
    public int[] findClosestElements(int[] arr, int k, int x) {
        int[][] pairs = new int[arr.length][];
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            int gap = Math.abs(value - x);
            pairs[i] = new int[] {gap, value};
        }
        // Nearest first. On a tie the smaller value comes first.
        int[][] byDistance = pairs.clone();
        Arrays.sort(byDistance, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int[] nearest = new int[k];
        for (int i = 0; i < k; i++) nearest[i] = byDistance[i][1];
        Arrays.sort(nearest);
        return nearest;
    }
}
