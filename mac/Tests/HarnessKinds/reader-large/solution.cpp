class Solution {
public:
    int findLarge(ArrayReader& reader) {
        int lo = 0, hi = reader.length() - 1;
        while (lo < hi) {
            int n = hi - lo + 1, half = n / 2, middle = n % 2;
            int c = reader.compareSub(lo, lo + half - 1, lo + half + middle, hi);
            if (c == 0) return lo + half;
            if (c > 0) hi = lo + half - 1;
            else lo = lo + half + middle;
        }
        return lo;
    }
};
