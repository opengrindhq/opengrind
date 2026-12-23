#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numSubarraysWithSum(vector<int>& nums, int goal) {
        unordered_map<int, int> seen;
        seen[0] = 1;
        int prefix = 0;
        long long answer = 0;
        for (int x : nums) {
            prefix += x;
            int need = prefix - goal;  // the total just before a stretch that ends here and sums to goal
            auto it = seen.find(need);
            int found = it == seen.end() ? 0 : it->second;
            answer += found;
            seen[prefix]++;
        }
        return (int)answer;
    }
};
