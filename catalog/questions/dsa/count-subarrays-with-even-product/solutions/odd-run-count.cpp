#include <vector>
using namespace std;

class Solution {
public:
    long long countEvenProductSubarrays(vector<int>& nums) {
        long long total = 0;
        long long oddRun = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] % 2 == 0) {
                oddRun = 0;
            } else {
                oddRun++;
            }
            int endsHere = i + 1;
            long long evenHere = endsHere - oddRun;
            total += evenHere;
        }
        return total;
    }
};
