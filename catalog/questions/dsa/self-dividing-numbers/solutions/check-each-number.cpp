#include <vector>
using namespace std;

class Solution {
public:
    vector<int> selfDividingNumbers(int left, int right) {
        vector<int> result;
        for (int n = left; n <= right; n++) {
            bool ok = true;
            for (int m = n; m > 0 && ok; m /= 10) {
                int d = m % 10;
                if (d == 0 || n % d != 0) {
                    ok = false;
                }
            }
            if (ok) {
                result.push_back(n);
            }
        }
        return result;
    }
};
