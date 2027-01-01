#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long beautifulSubarrays(vector<int>& nums) {
        unordered_map<int, long long> seen;  // how many times each running XOR came up
        seen[0] = 1;                         // the empty start counts once
        int running = 0;
        long long count = 0;
        for (int x : nums) {
            running ^= x;
            auto it = seen.find(running);
            long long found = it == seen.end() ? 0 : it->second;
            count += found;
            seen[running] = found + 1;
        }
        return count;
    }
};
