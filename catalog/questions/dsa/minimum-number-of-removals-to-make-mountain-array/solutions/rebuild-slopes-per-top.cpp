#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumMountainRemovals(vector<int>& nums) {
        int n = nums.size();
        vector<int> reversedNums(nums.rbegin(), nums.rend());
        int bestKept = 0;
        for (int top = 1; top < n - 1; top++) {
            vector<int> climbs = risingEndingAt(nums, top);  // worked out again for every top
            vector<int> falls = risingEndingAt(reversedNums, n - 1 - top);
            int up = climbs[top];
            int down = falls[n - 1 - top];
            if (up >= 2 && down >= 2) bestKept = max(bestKept, up + down - 1);
        }
        return n - bestKept;
    }

private:
    // The longest strictly rising run ending at each position up to end, by comparing pairs.
    vector<int> risingEndingAt(const vector<int>& seq, int end) {
        vector<int> lengths(end + 1, 1);
        for (int i = 0; i <= end; i++) {
            for (int j = 0; j < i; j++) {
                if (seq[j] < seq[i]) lengths[i] = max(lengths[i], lengths[j] + 1);
            }
        }
        return lengths;
    }
};
