#include <algorithm>
#include <set>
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
        int best = 0;
        // Every trip found so far, written out node by node, with its seconds. Longer trips join the end as we read.
        vector<pair<vector<int>, int>> trips = {{{0}, 0}};
        for (size_t i = 0; i < trips.size(); i++) {
            vector<int> trip = trips[i].first;
            int spent = trips[i].second;
            int node = trip.back();
            int quality = 0;
            if (node == 0) {
                set<int> nodes(trip.begin(), trip.end());
                for (int visited : nodes) quality += values[visited];
                best = max(best, quality);
            }
            for (auto [next, time] : roads[node]) {
                if (spent + time > maxTime) continue;
                vector<int> longer = trip;
                longer.push_back(next);
                trips.push_back({longer, spent + time});
            }
        }
        return best;
    }
};
