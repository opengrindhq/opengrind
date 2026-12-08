class Solution {
public:
    int findLargeIndex(ArrayReader& reader) {
        int lo = 0;
        int hi = reader.length() - 1;
        while (lo < hi) {
            int length = hi - lo + 1;
            int half = length / 2;
            if (length % 2 == 0) {
                int leftEnd = lo + half - 1;
                if (reader.compareSub(lo, leftEnd, leftEnd + 1, hi) > 0) {
                    hi = leftEnd;
                } else {
                    lo = leftEnd + 1;
                }
            } else {
                // The middle position is left out, so the two halves are the same size.
                int mid = lo + half;
                int c = reader.compareSub(lo, mid - 1, mid + 1, hi);
                if (c == 0) return mid;
                if (c > 0) {
                    hi = mid - 1;
                } else {
                    lo = mid + 1;
                }
            }
        }
        return lo;
    }
};
