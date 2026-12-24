#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPlatforms(vector<int>& arrival, vector<int>& departure) {
        vector<int> arrivals = arrival, departures = departure;
        sort(arrivals.begin(), arrivals.end());
        sort(departures.begin(), departures.end());
        int n = arrivals.size();
        int platforms = 0, best = 0, i = 0, j = 0;
        while (i < n) {
            int arrives = arrivals[i], leaves = departures[j];
            // An arrival at the same time as a departure takes a new platform, so arrivals go first.
            if (arrives <= leaves) {
                platforms++;
                best = max(best, platforms);
                i++;
            } else {
                platforms--;
                j++;
            }
        }
        return best;
    }
};
