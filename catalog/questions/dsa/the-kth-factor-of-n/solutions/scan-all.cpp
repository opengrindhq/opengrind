class Solution {
public:
    int kthFactor(int n, int k) {
        int count = 0;
        for (int d = 1; d <= n; d++) {
            int remainder = n % d;
            if (remainder == 0) {
                count++;
                if (count == k) {
                    return d;
                }
            }
        }
        return -1;
    }
};
