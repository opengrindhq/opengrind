#include <queue>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int numBusesToDestination(vector<vector<int>>& routes, int source, int target) {
        if (source == target) return 0;
        vector<unordered_set<int>> stops;
        for (auto& r : routes) stops.emplace_back(r.begin(), r.end());
        vector<int> rides(routes.size(), 0);  // 0 means not boarded yet
        queue<int> q;
        for (int i = 0; i < (int)routes.size(); i++) {
            if (stops[i].count(source)) {
                rides[i] = 1;
                q.push(i);
            }
        }
        while (!q.empty()) {
            int b = q.front();
            q.pop();
            if (stops[b].count(target)) return rides[b];
            for (int other = 0; other < (int)routes.size(); other++) {
                if (rides[other] == 0 && shareStop(stops[b], stops[other])) {
                    rides[other] = rides[b] + 1;
                    q.push(other);
                }
            }
        }
        return -1;
    }

private:
    bool shareStop(const unordered_set<int>& one, const unordered_set<int>& two) {
        if (one.size() > two.size()) return shareStop(two, one);
        for (int stop : one)
            if (two.count(stop)) return true;
        return false;
    }
};
