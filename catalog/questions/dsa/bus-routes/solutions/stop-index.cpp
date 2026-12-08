#include <queue>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int numBusesToDestination(vector<vector<int>>& routes, int source, int target) {
        if (source == target) return 0;
        unordered_map<int, vector<int>> busesAt;
        for (int b = 0; b < (int)routes.size(); b++)
            for (int stop : routes[b]) busesAt[stop].push_back(b);
        vector<int> rides(routes.size(), 0);  // 0 means not boarded yet
        unordered_set<int> seen{source};
        queue<int> q;
        for (int b : busesAt[source]) {
            rides[b] = 1;
            q.push(b);
        }
        while (!q.empty()) {
            int b = q.front();
            q.pop();
            for (int stop : routes[b]) {
                if (stop == target) return rides[b];
                if (!seen.insert(stop).second) continue;
                for (int nb : busesAt[stop]) {
                    if (rides[nb] == 0) {
                        rides[nb] = rides[b] + 1;
                        q.push(nb);
                    }
                }
            }
        }
        return -1;
    }
};
