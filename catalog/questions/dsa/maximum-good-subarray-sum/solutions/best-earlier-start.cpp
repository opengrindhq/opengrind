#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumSubarraySum(vector<int>& nums, int k) {
        unordered_map<long long, long long> lowest;  // value -> smallest running total before a start with that value
        long long prefix = 0, best = 0;
        bool found = false;
        for (int x : nums) {
            long long partners[2] = {(long long)x - k, (long long)x + k};
            for (long long partner : partners) {
                auto it = lowest.find(partner);
                if (it != lowest.end()) {
                    long long total = prefix + x - it->second;
                    if (!found || total > best) {
                        best = total;
                        found = true;
                    }
                }
            }
            auto it = lowest.find(x);
            if (it == lowest.end() || prefix < it->second) lowest[x] = prefix;
            prefix += x;
        }
        return found ? best : 0;
    }
};
