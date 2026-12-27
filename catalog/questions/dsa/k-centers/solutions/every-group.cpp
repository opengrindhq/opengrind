#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int kCenters(vector<vector<int>>& dist, int k) {
        int n = dist.size();
        int best = INT_MAX;
        for (int mask = 1; mask < (1 << n); mask++) {  // each bit of mask says whether one city has a server
            vector<int> servers;
            for (int s = 0; s < n; s++) {
                if (mask >> s & 1) servers.push_back(s);
            }
            if ((int)servers.size() != k) continue;
            vector<int> nearest(n, INT_MAX);
            for (int city = 0; city < n; city++) {
                for (int s : servers) nearest[city] = min(nearest[city], dist[city][s]);
            }
            int worst = *max_element(nearest.begin(), nearest.end());
            best = min(best, worst);
        }
        return best;
    }
};
