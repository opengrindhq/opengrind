class Solution {
public:
    int smallestValue(int n) {
        while (true) {
            int m = n, total = 0;
            for (int d = 2; d * d <= m; d++) {
                while (m % d == 0) {
                    m /= d;
                    total += d;
                }
            }
            if (m > 1) total += m;
            if (total == n) return n;
            n = total;
        }
    }
};
