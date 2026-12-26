#include <numeric>
using namespace std;

class Solution {
public:
    int sumGcd(int n) {
        int total = 0;
        for (int i = 1; i <= n; i++) {
            for (int j = i + 1; j <= n; j++) {
                int g = gcd(i, j);
                total += g;
            }
        }
        return total;
    }
};
