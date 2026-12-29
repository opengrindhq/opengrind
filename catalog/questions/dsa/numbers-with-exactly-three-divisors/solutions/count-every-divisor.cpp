#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numbersWithThreeDivisors(int n) {
        vector<int> result;
        for (int k = 1; k <= n; k++) {
            vector<int> divisors;
            for (int d = 1; d <= k; d++) {
                if (k % d == 0) divisors.push_back(d);
            }
            int count = divisors.size();
            if (count == 3) result.push_back(k);
        }
        return result;
    }
};
