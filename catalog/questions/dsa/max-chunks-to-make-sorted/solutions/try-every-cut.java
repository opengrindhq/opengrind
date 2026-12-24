import java.util.*;

class Solution {
    public int maxChunksToSorted(int[] arr) {
        int n = arr.length;
        int[] target = arr.clone();
        Arrays.sort(target);
        int best = 0;
        // Each bit says whether to cut after that position.
        for (int cuts = 0; cuts < (1 << (n - 1)); cuts++) {
            List<int[]> pieces = new ArrayList<>();
            int start = 0;
            for (int i = 0; i < n - 1; i++) {
                if ((cuts >> i & 1) == 1) {
                    pieces.add(Arrays.copyOfRange(arr, start, i + 1));
                    start = i + 1;
                }
            }
            pieces.add(Arrays.copyOfRange(arr, start, n));
            int[] joined = new int[n];
            int filled = 0;
            for (int[] piece : pieces) {
                Arrays.sort(piece);
                for (int value : piece) {
                    joined[filled++] = value;
                }
            }
            if (Arrays.equals(joined, target)) {
                best = Math.max(best, pieces.size());
            }
        }
        return best;
    }
}
