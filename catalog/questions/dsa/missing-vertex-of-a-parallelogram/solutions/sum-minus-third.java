class Solution {
    public long[] missingVertex(long x1, long y1, long x2, long y2, long x3, long y3) {
        return new long[]{x1 + x3 - x2, y1 + y3 - y2};
    }
}
