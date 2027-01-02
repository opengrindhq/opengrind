#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(vector<int>& nums1, vector<int>& nums2, int x) {
        int n = nums1.size();
        long long totalStart = 0, totalStep = 0;
        vector<pair<long long, long long>> items;  // (step, start)
        for (int i = 0; i < n; i++) {
            totalStart += nums1[i];
            totalStep += nums2[i];
            items.push_back({nums2[i], nums1[i]});
        }
        sort(items.begin(), items.end());  // smallest step first, so bigger steps take later seconds

        // saving[t]: the most that resets at seconds 1 to t can remove, using the values so far.
        vector<long long> saving(n + 1, 0);
        for (int used = 1; used <= n; used++) {
            long long step = items[used - 1].first, start = items[used - 1].second;
            for (int second = used; second >= 1; second--) {  // downward: one reset per value
                long long skip = saving[second];
                long long before = saving[second - 1];
                long long reached = start + step * second;  // what it has grown to at that second
                long long take = before + reached;
                saving[second] = max(skip, take);
            }
        }

        // More seconds can make the total worse, so look at every one, earliest first.
        for (int seconds = 0; seconds <= n; seconds++) {
            long long grown = totalStart + seconds * totalStep;
            long long removed = saving[seconds];
            long long lowest = grown - removed;
            if (lowest <= x) return seconds;
        }
        return -1;
    }
};
