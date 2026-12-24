class Solution {
    public int leftmostColumn(BinaryMatrix matrix) {
        List<Integer> size = matrix.dimensions();
        int rows = size.get(0), cols = size.get(1);
        int best = -1;
        int limit = cols;  // only columns left of this one can still beat the best
        for (int row = 0; row < rows; row++) {
            int lo = 0, hi = limit - 1, found = -1;
            while (lo <= hi) {
                int mid = (lo + hi) / 2;
                int cell = matrix.get(row, mid);
                if (cell == 1) {
                    found = mid;
                    hi = mid - 1;
                } else {
                    lo = mid + 1;
                }
            }
            if (found != -1) {
                best = found;
                limit = found;
            }
        }
        return best;
    }
}
