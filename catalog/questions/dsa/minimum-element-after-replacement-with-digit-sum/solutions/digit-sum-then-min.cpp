#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minElement(vector<int>& nums) {
        int best = INT_MAX;
        for (int x : nums) {
            int total = 0;
            int rest = x;
            while (rest > 0) {
                int digit = rest % 10;
                total += digit;
                rest /= 10;
            }
            best = min(best, total);
        }
        return best;
    }
};
