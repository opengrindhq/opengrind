#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestSecondToMarkIndices(vector<int>& nums, vector<int>& changeIndices) {
        int m = changeIndices.size();
        if (!workFits(nums, lastListings(changeIndices, nums.size(), m))) return -1;
        int low = 1, high = m;
        while (low < high) {
            int middle = (low + high) / 2;
            vector<int> last = lastListings(changeIndices, nums.size(), middle);
            bool fits = workFits(nums, last);
            if (fits) {
                high = middle;
            } else {
                low = middle + 1;
            }
        }
        return low;
    }

private:
    vector<int> lastListings(const vector<int>& changeIndices, int n, int limit) {
        // last[p] is the latest second up to limit that lists position p, or 0 if none does.
        vector<int> last(n + 1, 0);
        for (int second = 1; second <= limit; second++) last[changeIndices[second - 1]] = second;
        return last;
    }

    bool workFits(const vector<int>& nums, const vector<int>& last) {
        int n = nums.size();
        vector<pair<int, int>> marks;
        for (int p = 1; p <= n; p++) {
            if (last[p] == 0) return false;
            marks.push_back(make_pair(last[p], p));
        }
        sort(marks.begin(), marks.end());
        long long total = 0;
        for (int done = 0; done < n; done++) {
            int markSecond = marks[done].first, position = marks[done].second;
            int need = nums[position - 1];
            total += need;
            // The seconds before this mark, less the ones used by earlier marks.
            int free = markSecond - 1 - done;
            if (total > free) return false;
        }
        return true;
    }
};
