#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumOfFactors(vector<int>& nums) {
        vector<int> result;
        for (int x : nums) {
            int total = 0;
            for (int d = 1; d * d <= x; d++) {
                if (x % d == 0) {
                    total += d;
                    if (d != x / d) total += x / d;
                }
            }
            result.push_back(total);
        }
        return result;
    }
};
