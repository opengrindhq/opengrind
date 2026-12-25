class Solution {
public:
    int pivotInteger(int n) {
        int grandTotal = n * (n + 1) / 2;
        int left = 0;
        for (int x = 1; x <= n; x++) {
            left += x;
            int right = grandTotal - left + x;
            if (left == right) {
                return x;
            }
        }
        return -1;
    }
};
