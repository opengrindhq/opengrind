#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minOperations(vector<int>& nums) {
        vector<int> levels(nums);
        sort(levels.begin(), levels.end());
        levels.erase(unique(levels.begin(), levels.end()), levels.end());
        long long up = cost(nums, levels);
        reverse(levels.begin(), levels.end());
        long long down = cost(nums, levels);
        return min(up, down);
    }

private:
    long long cost(const vector<int>& nums, const vector<int>& levels) {
        vector<long long> best(levels.size(), 0);  // best[j]: fewest moves so far, with no number past levels[j]
        for (int x : nums) {
            for (size_t j = 0; j < levels.size(); j++) {
                long long above = best[j];
                long long moves = abs(levels[j] - x);
                long long ending = above + moves;  // x ends exactly on this level
                best[j] = ending;
                if (j > 0 && best[j - 1] < ending) best[j] = best[j - 1];  // x ends on an earlier level
            }
        }
        return best.back();
    }
};
