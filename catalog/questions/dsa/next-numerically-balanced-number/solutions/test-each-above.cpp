using namespace std;

class Solution {
public:
    int nextBalancedNumber(int n) {
        for (long long x = n + 1;; x++) {
            int count[10] = {0};
            for (long long y = x; y > 0; y /= 10) count[y % 10]++;
            bool ok = true;
            for (int d = 0; d < 10; d++) {
                if (count[d] != 0 && count[d] != d) {
                    ok = false;
                    break;
                }
            }
            if (ok) return (int)x;
        }
    }
};
