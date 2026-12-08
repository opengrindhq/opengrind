#include <algorithm>
#include <deque>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxLatency(vector<int>& capacities, vector<int>& loads) {
        int n = capacities.size();
        vector<int> excess(n), spare(n);
        for (int i = 0; i < n; i++) {
            excess[i] = max(0, loads[i] - capacities[i]);
            spare[i] = max(0, capacities[i] - loads[i]);
        }
        auto feasible = [&](int limit) {
            deque<pair<int, int>> needs, freeRoom;
            for (int p = 0; p < n; p++) {
                if (!needs.empty() && needs.front().first + limit < p) return false;
                while (!freeRoom.empty() && freeRoom.front().first + limit < p) freeRoom.pop_front();
                if (excess[p] > 0) {
                    int left = excess[p];
                    while (left > 0 && !freeRoom.empty()) {
                        int take = min(left, freeRoom.front().second);
                        freeRoom.front().second -= take;
                        left -= take;
                        if (freeRoom.front().second == 0) freeRoom.pop_front();
                    }
                    if (left > 0) needs.push_back({p, left});
                }
                if (spare[p] > 0) {
                    int left = spare[p];
                    while (left > 0 && !needs.empty()) {
                        int take = min(left, needs.front().second);
                        needs.front().second -= take;
                        left -= take;
                        if (needs.front().second == 0) needs.pop_front();
                    }
                    if (left > 0) freeRoom.push_back({p, left});
                }
            }
            return needs.empty();
        };
        if (!feasible(n - 1)) return -1;
        int lo = 0, hi = n - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (feasible(mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
