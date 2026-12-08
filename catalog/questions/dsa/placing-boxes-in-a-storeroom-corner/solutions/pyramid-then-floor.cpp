class Solution {
public:
    int minimumBoxes(int n) {
        long long total = n;
        long long k = 0;
        while ((k + 1) * (k + 2) * (k + 3) / 6 <= total) k++;
        long long floorCount = k * (k + 1) / 2;
        long long left = total - k * (k + 1) * (k + 2) / 6;

        long long extra = 0;
        while ((extra + 1) * (extra + 2) / 2 <= left) extra++;
        left -= extra * (extra + 1) / 2;
        floorCount += extra;

        if (left > 0) floorCount++;
        return (int)floorCount;
    }
};
