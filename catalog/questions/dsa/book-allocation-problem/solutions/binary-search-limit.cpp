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
                if (load + p > limit) {
                    count++;
                    load = p;
                } else {
                    load += p;
                }
            }
            return count;
        };
        int lo = *max_element(pages.begin(), pages.end());
        int hi = accumulate(pages.begin(), pages.end(), 0);
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (studentsNeeded(mid) <= students) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }
};
