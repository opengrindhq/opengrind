#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findRightInterval(vector<vector<int>>& intervals) {
        int n = intervals.size();
        // Sort the starts once, remembering which interval each one came from.
        vector<int> order(n);
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        sort(order.begin(), order.end(), [&](int a, int b) { return intervals[a][0] < intervals[b][0]; });
        vector<int> starts(n);
        for (int k = 0; k < n; k++) {
            starts[k] = intervals[order[k]][0];
        }
        vector<int> answer(n);
        for (int i = 0; i < n; i++) {
            int end = intervals[i][1];
            // Binary search for the first start at or after this end.
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int start = starts[mid];
                if (start < end) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            answer[i] = lo < n ? order[lo] : -1;
        }
        return answer;
    }
};
