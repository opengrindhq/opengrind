class Solution {
    public int longestMountain(int[] arr) {
        int best = 0, up = 0, down = 0;
        for (int i = 1; i < arr.length; i++) {
            if (arr[i] > arr[i - 1]) {
                if (down > 0) {
                    // A new climb after a fall: the old mountain is over.
                    up = 0;
                    down = 0;
                }
                up++;
            } else if (arr[i] < arr[i - 1] && up > 0) {
                down++;
                best = Math.max(best, up + down + 1);
            } else {
                // A flat step breaks every piece.
                up = 0;
                down = 0;
            }
        }
        return best;
    }
}
