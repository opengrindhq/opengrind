#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPairsByDistance(int n, int x, int y) {
        vector<vector<int>> streets(n + 1);
        for (int house = 1; house < n; house++) {
            streets[house].push_back(house + 1);
            streets[house + 1].push_back(house);
        }
        streets[x].push_back(y);
        streets[y].push_back(x);
        vector<int> counts(n, 0);
        for (int start = 1; start <= n; start++) {
            vector<int> steps(n + 1, -1);  // -1 means not reached yet
            steps[start] = 0;
            vector<int> line = {start};
            size_t i = 0;
            while (i < line.size()) {
                int here = line[i];
                i++;
                for (int near : streets[here]) {
                    if (steps[near] == -1) {
                        steps[near] = steps[here] + 1;
                        counts[steps[near] - 1]++;
                        line.push_back(near);
                    }
                }
            }
        }
        return counts;
    }
};
