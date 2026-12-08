#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int getLargestOutlier(vector<int>& nums) {
        unordered_map<int, int> counts;
        long long total = 0;
        for (int x : nums) {
            counts[x]++;
            total += x;
        }
        bool found = false;
        long long best = 0;
        for (auto& kv : counts) {
            long long t = kv.first;
            long long outlier = total - 2 * t;
            if (outlier < -1000000000LL || outlier > 1000000000LL) continue;
            auto it = counts.find((int)outlier);
            if (it == counts.end()) continue;
            if (outlier == t && kv.second < 2) continue;
            if (!found || outlier > best) {
                best = outlier;
                found = true;
            }
        }
        return (int)best;
    }
};
