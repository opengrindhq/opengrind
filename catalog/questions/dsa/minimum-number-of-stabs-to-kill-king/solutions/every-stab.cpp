#include <algorithm>
using namespace std;

class Solution {
public:
    int minStabs(int n) {
        if (n == 0) return 0;
        int rest = minStabs(n - 1);
        for (int d = 2; d * d <= n; d++) {
            if (n % d == 0) {
                int larger = n / d;
                rest = min(rest, minStabs(larger));
            }
        }
        int fewest = rest + 1;
        return fewest;
    }
};
