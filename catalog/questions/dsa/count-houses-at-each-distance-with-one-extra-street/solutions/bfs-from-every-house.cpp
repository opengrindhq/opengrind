#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> countPairsByDistance(int n, int x, int y) {
        vector<vector<int>> streets(n + 1);
        for (int house = 1; house < n; house++) {
            streets[house].push_back(house + 1);
            streets[house + 1].push_back(house);
        }
        streets[x].push_back(y);
        streets[y].push_back(x);
        vector<long long> counts(n, 0);
        for (int start = 1; start <= n; start++) {
            vector<int> dist(n + 1, -1);
            dist[start] = 0;
            vector<int> queue = {start};
            for (size_t i = 0; i < queue.size(); i++) {
                int house = queue[i];
                for (int other : streets[house]) {
                    if (dist[other] < 0) {
                        dist[other] = dist[house] + 1;
                        counts[dist[other] - 1]++;
                        queue.push_back(other);
                    }
                }
            }
        }
        return counts;
    }
};
