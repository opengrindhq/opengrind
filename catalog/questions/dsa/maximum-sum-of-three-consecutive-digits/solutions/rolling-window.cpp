#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxThreeSum(string& digits) {
        int n = (int)digits.size();
        int window = 0;
        for (int i = 0; i < 3; i++) window += digits[i] - '0';
        int best = window;
        for (int i = 3; i < n; i++) {
            window += (digits[i] - '0') - (digits[i - 3] - '0');
            best = max(best, window);
        }
        return best;
    }
};
