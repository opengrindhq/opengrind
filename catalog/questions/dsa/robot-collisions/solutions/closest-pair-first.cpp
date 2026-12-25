#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> survivedRobotsHealths(vector<int>& positions, vector<int>& healths, string directions) {
        vector<int> health(healths);
        // Robots still on the line, in order of position. Neighbours can only meet when the left one moves right
        // and the right one moves left. The closest such pair always collides next.
        vector<int> alive(positions.size());
        iota(alive.begin(), alive.end(), 0);
        sort(alive.begin(), alive.end(), [&](int a, int b) { return positions[a] < positions[b]; });
        while (true) {
            pair<int, int> best = {-1, -1};  // the smallest gap and where its pair stands
            for (int k = 0; k + 1 < (int)alive.size(); k++) {
                int a = alive[k], b = alive[k + 1];
                if (directions[a] == 'R' && directions[b] == 'L') {
                    int gap = positions[b] - positions[a];
                    if (best.second < 0 || gap < best.first) best = {gap, k};
                }
            }
            if (best.second < 0) break;
            int k = best.second;
            int a = alive[k], b = alive[k + 1];
            int left = health[a], right = health[b];
            if (left < right) {
                health[a] = 0;
                health[b] = right - 1;
                alive.erase(alive.begin() + k);
            } else if (left > right) {
                health[b] = 0;
                health[a] = left - 1;
                alive.erase(alive.begin() + k + 1);
            } else {
                health[a] = 0;
                health[b] = 0;
                alive.erase(alive.begin() + k, alive.begin() + k + 2);
            }
        }
        vector<int> result;
        for (int h : health) {
            if (h > 0) result.push_back(h);
        }
        return result;
    }
};
