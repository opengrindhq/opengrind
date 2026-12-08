#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> messagesAround(vector<int>& ids, int target) {
        int lo = 0, hi = (int)ids.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (ids[mid] < target) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        int spot = lo;
        int n = (int)ids.size();
        int end = spot + 5;
        if (spot < n && ids[spot] == target) {
            end = spot + 6;
        }
        end = min(end, n);
        int start = max(0, spot - 5);
        return vector<int>(ids.begin() + start, ids.begin() + end);
    }
};
