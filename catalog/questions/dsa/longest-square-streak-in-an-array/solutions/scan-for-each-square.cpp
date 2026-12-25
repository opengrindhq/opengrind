#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSquareStreak(vector<int>& nums) {
        const long long limit = 100000;  // no value in the list is larger
        int best = -1;
        for (int start : nums) {
            long long value = start;
            int length = 1;
            while (value * value <= limit) {
                long long square = value * value;
                // Each square is looked for by scanning the list from the front.
                bool found = find(nums.begin(), nums.end(), (int)square) != nums.end();
                if (!found) break;
                value = square;
                length++;
            }
            if (length >= 2) best = max(best, length);
        }
        return best;
    }
};
