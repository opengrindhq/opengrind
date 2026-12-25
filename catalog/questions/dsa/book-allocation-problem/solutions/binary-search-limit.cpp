#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int bookAllocation(vector<int>& pages, int students) {
        if (students > (int)pages.size()) return -1;
        auto studentsNeeded = [&](int limit) {
            int count = 1;
            int load = 0;
            for (int p : pages) {
                int grown = load + p;
                if (grown > limit) {
                    count++;
                    load = p;
                } else {
                    load = grown;
                }
            }
            return count;
        };
        int lo = *max_element(pages.begin(), pages.end());
        int total = accumulate(pages.begin(), pages.end(), 0);
        int hi = total;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int needed = studentsNeeded(mid);
            if (needed <= students) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }
};
