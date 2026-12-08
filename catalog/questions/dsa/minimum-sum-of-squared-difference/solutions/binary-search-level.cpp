#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minSumSquareDiff(vector<int>& nums1, vector<int>& nums2, int k1, int k2) {
        vector<long long> diffs;
        for (size_t i = 0; i < nums1.size(); i++) diffs.push_back(abs(nums1[i] - nums2[i]));
        long long moves = (long long)k1 + k2;
        // Moves needed to bring every gap down to `level`.
        auto cost = [&](long long level) {
            long long total = 0;
            for (long long d : diffs)
                if (d > level) total += d - level;
            return total;
        };
        if (cost(0) <= moves) return 0;
        long long low = 1, high = *max_element(diffs.begin(), diffs.end());
        while (low < high) {
            long long mid = (low + high) / 2;
            if (cost(mid) <= moves) high = mid;
            else low = mid + 1;
        }
        long long level = low;
        long long left = moves - cost(level);
        long long atLevel = 0, result = 0;
        for (long long d : diffs) {
            if (d >= level) atLevel++;
            else result += d * d;
        }
        return result + (atLevel - left) * level * level + left * (level - 1) * (level - 1);
    }
};
