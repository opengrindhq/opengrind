#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRunTime(int n, vector<int>& batteries) {
        long long best = 0;  // the longest run known to work
        while (true) {
            long long minutes = best + 1;
            // In a run of this length a battery can serve for at most the whole run.
            long long usable = 0;
            for (int charge : batteries) usable += min<long long>(charge, minutes);
            long long needed = n * minutes;
            if (usable < needed) return best;  // this run is too long, so every longer one is too
            best = minutes;
        }
    }
};
