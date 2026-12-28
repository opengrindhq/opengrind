import java.util.Arrays;

class Solution {
    public int[] prevPermOpt1(int[] arr) {
        int n = arr.length;
        int[] best = null;  // null until a smaller list is found
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int[] candidate = arr.clone();
                candidate[i] = arr[j];
                candidate[j] = arr[i];
                // Only a swap that puts a smaller value first makes the list smaller.
                if (arr[i] > arr[j]) {
                    if (best == null || Arrays.compare(candidate, best) > 0) best = candidate;
                }
            }
        }
        return best != null ? best : arr.clone();
    }
}
