#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int closestMeetingNode(vector<int>& edges, int node1, int node2) {
        int n = edges.size();
        vector<int> from1(n, -1), from2(n, -1);
        recordTrips(edges, node1, from1);
        recordTrips(edges, node2, from2);
        int best = -1, bestLonger = 0;
        for (int city = 0; city < n; city++) {
            if (from1[city] == -1 || from2[city] == -1) continue;
            int longer = max(from1[city], from2[city]);
            // Strictly smaller only, so a tie keeps the city with the smaller number.
            if (best == -1 || longer < bestLonger) {
                best = city;
                bestLonger = longer;
            }
        }
        return best;
    }

private:
    // Writes the roads from start to each city it reaches. The others keep -1.
    void recordTrips(const vector<int>& edges, int start, vector<int>& trips) {
        int city = start, count = 0;
        while (city != -1 && trips[city] == -1) {
            trips[city] = count;
            city = edges[city];
            count++;
        }
    }
};
