#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSquaredIndexSum(vector<int>& x) {
        sort(x.begin(), x.end(), greater<int>());
        long long total = 0;
        for (int i = 0; i < (int)x.size(); i++) {
            long long d = x[i] - i;
            total += d * d;
        }
        return total;
    }
};
