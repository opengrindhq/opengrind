#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumOfFactors(vector<int>& nums) {
        vector<int> result;
        for (int x : nums) {
            int total = 0;
            for (int d = 1; d * d <= x; d++) {
                int remainder = x % d;
                if (remainder == 0) {
                    int partner = x / d;
                    total += d;
                    if (d != partner) total += partner;
                }
            }
            result.push_back(total);
        }
        return result;
    }
};
