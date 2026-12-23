#include <vector>
using namespace std;

class Solution {
    long long furthest(const vector<vector<int>>& chosen, int startFuel) {
        long long fuel = startFuel;
        long long at = 0;
        long long reach = at + fuel;  // the furthest mile the car can get to on the fuel it has
        for (const vector<int>& station : chosen) {
            int pos = station[0], amount = station[1];
            if (reach < pos) break;  // it runs dry before this station
            fuel -= pos - at;
            at = pos;
            fuel += amount;
            reach = at + fuel;
        }
        return reach;
    }

    // Does any set work that adds `left` more stations to chosen, all from position `from` on?
    bool anyWorks(int left, int from, vector<vector<int>>& chosen, int target, int startFuel,
                  const vector<vector<int>>& stations) {
        if (left == 0) {
            long long reach = furthest(chosen, startFuel);
            return reach >= target;
        }
        for (int i = from; i + left <= (int)stations.size(); i++) {
            chosen.push_back(stations[i]);
            bool found = anyWorks(left - 1, i + 1, chosen, target, startFuel, stations);
            chosen.pop_back();
            if (found) return true;
        }
        return false;
    }

public:
    int minRefuelStops(int target, int startFuel, vector<vector<int>>& stations) {
        // Try every set of stations, smallest sets first, and return the size of the first set that works.
        for (int size = 0; size <= (int)stations.size(); size++) {
            vector<vector<int>> chosen;
            if (anyWorks(size, 0, chosen, target, startFuel, stations)) return size;
        }
        return -1;
    }
};
