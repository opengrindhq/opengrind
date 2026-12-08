#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumZero(int n) {
        vector<int> values;
        for (int k = 1; k <= n / 2; k++) {
            values.push_back(k);
            values.push_back(-k);
        }
        // An odd count needs a zero: it is its own value, so it adds nothing to the total.
        if (n % 2 == 1) {
            values.push_back(0);
        }
        return values;
    }
};
