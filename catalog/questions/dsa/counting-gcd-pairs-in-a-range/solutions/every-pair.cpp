#include <numeric>
using namespace std;

class Solution {
public:
    long long countGcdPairs(int low, int high, int g) {
        long long total = 0;
        for (int x = low; x <= high; x++) {
            for (int y = low; y <= high; y++) {
                int divisor = gcd(x, y);
                if (divisor == g) total++;
            }
        }
        return total;
    }
};
