#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minSumSquareDiff(vector<int>& nums1, vector<int>& nums2, int k1, int k2) {
        vector<long long> gaps;
        for (size_t i = 0; i < nums1.size(); i++) gaps.push_back(abs(nums1[i] - nums2[i]));
        long long moves = (long long)k1 + k2;
        // Steps needed to cut every gap down to `level`. A gap at or below it costs nothing.
        auto cost = [&](long long level) {
            long long total = 0;
            for (long long gap : gaps)
                if (gap > level) total += gap - level;
            return total;
        };
        long long toZero = cost(0);
        if (toZero <= moves) return 0;
        // Find the lowest level the steps can pay for. A higher level never costs more.
        long long low = 1, high = *max_element(gaps.begin(), gaps.end());
        while (low < high) {
            long long mid = (low + high) / 2;
            long long need = cost(mid);
            if (need <= moves) high = mid;
            else low = mid + 1;
        }
        long long level = low;
        long long spent = cost(level);
        long long left = moves - spent;  // always fewer than the gaps at `level`
        long long atLevel = 0;
        long long below = 0;  // the squares of the gaps no step touches
        for (long long gap : gaps) {
            if (gap >= level) {
                atLevel++;
            } else {
                long long square = gap * gap;
                below += square;
            }
        }
        // Each step left over takes one more gap from `level` to one lower.
        long long lower = level - 1;
        long long stay = atLevel - left;
        long long total = below + stay * level * level + left * lower * lower;
        return total;
    }
};
