class Solution {
public:
    int kthDigit(int n, int m, int k) {
        long long p = 1;
        for (int i = 0; i < m; i++) p *= n;
        long long unit = 1;
        for (int i = 1; i < k; i++) unit *= 10;
        return (int)((p / unit) % 10);
    }
};
