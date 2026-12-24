#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int numBusesToDestination(vector<vector<int>>& routes, int source, int target) {
        if (source == target) return 0;
        unordered_set<int> seen{source};
        unordered_set<int> reached{source};
        vector<bool> ridden(routes.size(), false);
        int rides = 0;
        while (!reached.empty()) {
            rides++;
            unordered_set<int> frontier = move(reached);  // board from the last round's new stops
            reached.clear();
            for (int b = 0; b < (int)routes.size(); b++) {
                if (ridden[b] || !servesAny(routes[b], frontier)) continue;
                ridden[b] = true;
                for (int stop : routes[b]) {
                    if (stop == target) return rides;
                    if (seen.insert(stop).second) reached.insert(stop);
                }
            }
        }
        return -1;
    }

private:
    bool servesAny(const vector<int>& stops, const unordered_set<int>& frontier) {
        for (int stop : stops)
            if (frontier.count(stop)) return true;
        return false;
    }
};
