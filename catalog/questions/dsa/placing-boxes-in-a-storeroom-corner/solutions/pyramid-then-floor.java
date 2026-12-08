class Solution {
    public int minimumBoxes(int n) {
        long total = n;
        long k = 0;
        while ((k + 1) * (k + 2) * (k + 3) / 6 <= total) k++;
        long floorCount = k * (k + 1) / 2;
        long left = total - k * (k + 1) * (k + 2) / 6;

        long extra = 0;
        while ((extra + 1) * (extra + 2) / 2 <= left) extra++;
        left -= extra * (extra + 1) / 2;
        floorCount += extra;

        if (left > 0) floorCount++;
        return (int) floorCount;
    }
}
