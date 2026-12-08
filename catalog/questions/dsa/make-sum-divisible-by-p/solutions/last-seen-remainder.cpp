#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minSubarray(vector<int>& nums, int p) {
        long long total = 0;
        for (int x : nums) total += x;
        long long target = total % p;
        if (target == 0) return 0;
        int n = nums.size();
        unordered_map<long long, int> lastSeen;
        lastSeen[0] = 0;
        long long running = 0;
        int best = n;
        for (int j = 1; j <= n; j++) {
            running = (running + nums[j - 1]) % p;
            long long wanted = ((running - target) % p + p) % p;
            auto it = lastSeen.find(wanted);
            if (it != lastSeen.end() && j - it->second < n) best = min(best, j - it->second);
            lastSeen[running] = j;
        }
        return best < n ? best : -1;
    }
};
