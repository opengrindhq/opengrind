#include <vector>
using namespace std;

class Solution {
public:
    int subarraysDivByK(vector<int>& nums, int k) {
        vector<int> seen(k, 0);  // seen[r]: how many running totals so far left remainder r
        seen[0] = 1;             // the empty running total, before the first number
        int remainder = 0;
        int count = 0;
        for (int x : nums) {
            int carried = remainder + x;
            remainder = (carried % k + k) % k;  // C++ keeps the sign, so fix it
            int found = seen[remainder];
            count += found;
            seen[remainder]++;
        }
        return count;
    }
};
