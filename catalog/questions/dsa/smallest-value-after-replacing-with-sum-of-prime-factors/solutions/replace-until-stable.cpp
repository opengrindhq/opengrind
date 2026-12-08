class Solution {
public:
    int smallestValue(int n) {
        while (true) {
            int total = 0, m = n;
            for (int d = 2; d * d <= m; d++) {
                while (m % d == 0) {
                    total += d;
                    m /= d;
                }
            }
            if (m > 1) total += m;
            if (total == n) return n;
            n = total;
        }
    }
};
