#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSquareStreak(vector<int>& nums) {
        const long long limit = 100000;  // no value in the list is larger
        unordered_set<long long> present(nums.begin(), nums.end());
        int best = -1;
        for (long long start : present) {
            long long value = start;
            int length = 1;
            long long square = value * value;
            while (square <= limit && present.count(square)) {
                value = square;
                length++;
                square = value * value;
            }
            if (length >= 2) best = max(best, length);
        }
        return best;
    }
};
