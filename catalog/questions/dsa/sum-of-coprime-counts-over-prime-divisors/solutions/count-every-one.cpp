#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> coprimePrimeSums(int n) {
        vector<int> s(n + 1, 0);
        for (int m = 1; m <= n; m++) {
            int rest = m;
            for (int p = 2; p <= m; p++) {
                if (rest % p != 0) continue;
                while (rest % p == 0) rest /= p;
                int x = m / p;
                int last = x + 1;
                int c = 0;
                for (int k = 1; k <= last; k++) {
                    if (gcd(k, x) == 1) c++;
                }
                s[m] += c;
            }
        }
        return vector<int>(s.begin() + 1, s.end());
    }
};
