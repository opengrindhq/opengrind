#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int subarraySum(vector<int>& nums, int k) {
        // seen[t] is how many times the running total t has come up; the empty start counts once.
        unordered_map<int, int> seen;
        seen[0] = 1;
        int total = 0, count = 0;
        for (int x : nums) {
            total += x;
            auto it = seen.find(total - k);
            if (it != seen.end()) count += it->second;
            seen[total]++;
        }
        return count;
    }
};
