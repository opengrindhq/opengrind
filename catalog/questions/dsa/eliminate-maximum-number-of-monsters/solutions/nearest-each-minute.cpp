#include <vector>
using namespace std;

class Solution {
public:
    int eliminateMaximum(vector<int>& dist, vector<int>& speed) {
        int n = dist.size();
        vector<int> arrivals(n), alive(n);
        for (int i = 0; i < n; i++) {
            int whole = dist[i] / speed[i];  // full minutes it walks
            int left = dist[i] % speed[i];   // what is still to go after them
            // The first whole minute at which this monster is in the city.
            arrivals[i] = left > 0 ? whole + 1 : whole;
            alive[i] = i;
        }
        int shots = 0;
        while (!alive.empty()) {
            int at = 0;
            for (int k = 1; k < (int)alive.size(); k++) {
                if (arrivals[alive[k]] < arrivals[alive[at]]) at = k;
            }
            int soonest = alive[at];
            if (arrivals[soonest] <= shots) break;
            alive.erase(alive.begin() + at);
            shots++;
        }
        return shots;
    }
};
