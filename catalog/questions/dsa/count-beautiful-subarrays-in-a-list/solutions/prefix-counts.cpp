#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long beautifulSubarrays(vector<int>& nums) {
        unordered_map<int, long long> seen;
        seen[0] = 1;
        int running = 0;
        long long count = 0;
        for (int x : nums) {
            running ^= x;
            auto it = seen.find(running);
            if (it != seen.end()) count += it->second;
            seen[running]++;
        }
        return count;
    }
};
