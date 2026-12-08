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
            auto it = seen.find(prefix - goal);
            if (it != seen.end()) {
                answer += it->second;
            }
            seen[prefix]++;
        }
        return (int)answer;
    }
};
