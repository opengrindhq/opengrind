#include <vector>
using namespace std;

class Solution {
public:
    int kthFactor(int n, int k) {
        vector<int> small, partners;
        for (int d = 1; d * d <= n; d++) {
            if (n % d == 0) {
                small.push_back(d);
                if (d != n / d) {
                    partners.push_back(n / d);
                }
            }
        }
        vector<int> factors = small;
        for (int i = (int)partners.size() - 1; i >= 0; i--) {
            factors.push_back(partners[i]);
        }
        return k <= (int)factors.size() ? factors[k - 1] : -1;
    }
};
