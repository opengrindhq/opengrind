#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPlatforms(vector<int>& arrival, vector<int>& departure) {
        int best = 0;
        for (int t : arrival) {
            int present = 0;
            for (int k = 0; k < (int)arrival.size(); k++) {
                if (arrival[k] <= t && t <= departure[k]) present++;
            }
            best = max(best, present);
        }
        return best;
    }
};
