#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minTrips(vector<vector<int>>& boxes, int portsCount, int maxBoxes, int maxWeight) {
        int n = boxes.size();
        vector<int> fewest(n + 1, 0);  // fewest[b]: the fewest trips that deliver every box before box b
        for (int last = 0; last < n; last++) {
            int trips = 2;  // out to the first port, and back from the last one
            long long weight = 0;
            int best = INT_MAX;
            for (int first = last; first >= 0; first--) {
                weight += boxes[first][1];
                if (last - first + 1 > maxBoxes || weight > maxWeight) {
                    break;
                }
                if (first < last && boxes[first][0] != boxes[first + 1][0]) {
                    trips++;
                }
                best = min(best, fewest[first] + trips);
            }
            fewest[last + 1] = best;
        }
        return fewest[n];
    }
};
