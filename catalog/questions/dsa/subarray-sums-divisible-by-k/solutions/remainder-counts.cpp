#include <vector>
using namespace std;

class Solution {
public:
    int subarraysDivByK(vector<int>& nums, int k) {
        vector<long long> counts(k, 0);
        counts[0] = 1;  // the empty running total, before the first number
        int remainder = 0;
        long long total = 0;
        for (int x : nums) {
            remainder = ((remainder + x) % k + k) % k;  // C++ keeps the sign, so fix it
            total += counts[remainder];
            counts[remainder]++;
        }
        return (int)total;
    }
};
