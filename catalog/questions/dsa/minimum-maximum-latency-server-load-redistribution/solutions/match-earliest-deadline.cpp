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
            deque<pair<int, int>> needs, room;
            for (int p = 0; p < n; p++) {
                if (!needs.empty() && needs.front().first + limit < p) return false;
                while (!room.empty() && room.front().first + limit < p) room.pop_front();
                if (excess[p] > 0) {
                    int left = excess[p];
                    while (left > 0 && !room.empty()) {
                        int take = min(left, room.front().second);
                        room.front().second -= take;
                        left -= take;
                        if (room.front().second == 0) room.pop_front();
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
                    if (left > 0) room.push_back({p, left});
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
