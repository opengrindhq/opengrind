#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int closestMeetingNode(vector<int>& edges, int node1, int node2) {
        int n = edges.size();
        auto tripsFrom = [&](int start) {
            vector<int> trips(n, -1);
            int city = start, count = 0;
            while (city != -1 && trips[city] == -1) {
                trips[city] = count;
                city = edges[city];
                count++;
            }
            return trips;
        };
        vector<int> from1 = tripsFrom(node1);
        vector<int> from2 = tripsFrom(node2);
        int best = -1, bestLonger = 0;
        for (int city = 0; city < n; city++) {
            if (from1[city] == -1 || from2[city] == -1) continue;
            int longer = max(from1[city], from2[city]);
            if (best == -1 || longer < bestLonger) {
                best = city;
                bestLonger = longer;
            }
        }
        return best;
    }
};
