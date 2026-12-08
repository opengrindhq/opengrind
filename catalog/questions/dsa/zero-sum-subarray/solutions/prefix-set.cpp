#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasZeroSumSubarray(vector<int>& nums) {
        unordered_set<long long> seen = {0};
        long long total = 0;
        for (int x : nums) {
            total += x;
            if (seen.count(total)) return true;
            seen.insert(total);
        }
        return false;
    }
};
