#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasZeroSumSubarray(vector<int>& nums) {
        unordered_set<long long> seen = {0};  // the total before any number
        long long total = 0;
        for (int x : nums) {
            total += x;
            if (seen.count(total)) return true;  // the numbers since then add up to 0
            seen.insert(total);
        }
        return false;
    }
};
