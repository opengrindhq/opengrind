#include <vector>
#include <algorithm>
#include <numeric>
using namespace std;

class Solution {
public:
    int carFleet(int target, vector<int>& position, vector<int>& speed) {
        int n = position.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return position[a] > position[b]; });
        long long latestDist = 0, latestSpeed = 1;
        int fleets = 0;
        for (int i : order) {
            long long dist = target - position[i];
            long long spd = speed[i];
            double hours = (double) dist / spd;  // the car's time alone, only for reading along: it may be rounded
            // Is hours later than the latest so far? Compare the two fractions without dividing.
            if (dist * latestSpeed > latestDist * spd) {
                fleets++;
                latestDist = dist;
                latestSpeed = spd;
            }
        }
        return fleets;
    }
};
