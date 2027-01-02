#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int bestRoundTrip(vector<int>& values, vector<vector<int>>& edges, int maxTime) {
        int n = values.size();
        vector<vector<pair<int, int>>> roads(n);
        for (auto& e : edges) {
            roads[e[0]].push_back({e[1], e[2]});
            roads[e[1]].push_back({e[0], e[2]});
        }
        vector<int> timesOnTrip(n, 0);
        timesOnTrip[0] = 1;
        int best = values[0];
        explore(0, 0, values[0], values, roads, timesOnTrip, maxTime, best);
        return best;
    }

private:
    void explore(int node, int spent, int quality, const vector<int>& values,
                 const vector<vector<pair<int, int>>>& roads, vector<int>& timesOnTrip,
                 int maxTime, int& best) {
        if (node == 0) best = max(best, quality);
        int secondsLeft = maxTime - spent;
        for (auto [next, time] : roads[node]) {
            if (time > secondsLeft) continue;
            int gain = timesOnTrip[next] == 0 ? values[next] : 0;
            timesOnTrip[next]++;
            explore(next, spent + time, quality + gain, values, roads, timesOnTrip,
                    maxTime, best);
            timesOnTrip[next]--;
        }
    }
};
