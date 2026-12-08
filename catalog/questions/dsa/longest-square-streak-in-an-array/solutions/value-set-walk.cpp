#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSquareStreak(vector<int>& nums) {
        unordered_set<long long> present(nums.begin(), nums.end());
        int best = -1;
        for (long long start : present) {
            long long value = start;
            int length = 1;
            while (value * value <= 100000LL && present.count(value * value)) {
                value *= value;
                length++;
            }
            if (length >= 2) best = max(best, length);
        }
        return best;
    }
};
