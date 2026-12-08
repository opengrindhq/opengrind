#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestSecondToMarkIndices(vector<int>& nums, vector<int>& changeIndices) {
        int m = changeIndices.size();
        if (!feasible(nums, changeIndices, m)) return -1;
        int low = 1, high = m;
        while (low < high) {
            int middle = (low + high) / 2;
            if (feasible(nums, changeIndices, middle)) {
                high = middle;
            } else {
                low = middle + 1;
            }
        }
        return low;
    }

private:
    bool feasible(const vector<int>& nums, const vector<int>& changeIndices, int limit) {
        int n = nums.size();
        // last[p] is the latest second up to limit that lists position p, or 0 if none does.
        vector<int> last(n + 1, 0);
        for (int second = 1; second <= limit; second++) last[changeIndices[second - 1]] = second;
        vector<pair<int, int>> marks;
        for (int p = 1; p <= n; p++) {
            if (last[p] == 0) return false;
            marks.push_back(make_pair(last[p], p));
        }
        sort(marks.begin(), marks.end());
        long long total = 0;
        for (int done = 0; done < (int)marks.size(); done++) {
            total += nums[marks[done].second - 1];
            if (total > marks[done].first - 1 - done) return false;
        }
        return true;
    }
};
