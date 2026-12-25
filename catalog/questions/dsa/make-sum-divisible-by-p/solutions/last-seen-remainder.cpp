#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minSubarray(vector<int>& nums, int p) {
        int n = nums.size();
        long long total = 0;  // up to 10^14, past 32 bits
        for (int x : nums) total += x;
        long long extra = total % p;  // how far the total is past a multiple of p
        if (extra == 0) return 0;
        // remainder -> the latest position a run can start at with that remainder before it
        unordered_map<long long, int> lastSeen;
        lastSeen[0] = 0;
        long long running = 0;
        int best = n;
        for (int j = 1; j <= n; j++) {
            int x = nums[j - 1];
            running = (running + x) % p;
            long long wanted = (running - extra + p) % p;  // + p keeps it from going negative
            auto it = lastSeen.find(wanted);
            int start = it != lastSeen.end() ? it->second : -1;
            if (start >= 0) {
                int length = j - start;
                if (length < n) best = min(best, length);
            }
            lastSeen[running] = j;
        }
        return best < n ? best : -1;
    }
};
