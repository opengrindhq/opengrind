#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countBadPairs(vector<int>& nums) {
        unordered_map<long long, long long> seen;  // how many earlier positions had each value of nums[i] - i
        long long good = 0;
        for (long long i = 0; i < (long long)nums.size(); i++) {
            long long key = nums[i] - i;
            good += seen[key];
            seen[key]++;
        }
        long long n = nums.size();
        return n * (n - 1) / 2 - good;
    }
};
