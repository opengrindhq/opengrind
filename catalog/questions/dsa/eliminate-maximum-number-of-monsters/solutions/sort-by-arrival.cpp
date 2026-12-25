#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int eliminateMaximum(vector<int>& dist, vector<int>& speed) {
        int n = dist.size();
        vector<int> arrivals(n);
        for (int i = 0; i < n; i++) {
            int whole = dist[i] / speed[i];  // full minutes it walks
            int left = dist[i] % speed[i];   // what is still to go after them
            // The first whole minute at which this monster is in the city.
            arrivals[i] = left > 0 ? whole + 1 : whole;
        }
        sort(arrivals.begin(), arrivals.end());
        for (int shot = 0; shot < n; shot++) {
            int arrival = arrivals[shot];
            // Shot number `shot` is fired at minute `shot`, and must come before this monster arrives.
            if (arrival <= shot) {
                return shot;
            }
        }
        return n;
    }
};
