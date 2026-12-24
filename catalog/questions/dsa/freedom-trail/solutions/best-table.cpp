#include <algorithm>
#include <climits>
#include <cstdlib>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int findRotateSteps(string ring, string key) {
        int r = ring.size(), m = key.size();
        map<char, vector<int>> copies;
        for (int i = 0; i < r; i++) copies[ring[i]].push_back(i);
        // cost[p]: fewest steps to spell the rest of the word when dial position p is under the pointer.
        vector<int> cost(r, 0);
        for (int i = m - 1; i >= 0; i--) {
            char letter = key[i];
            vector<int> row(r, 0);
            for (int p = 0; p < r; p++) {
                int best = INT_MAX;
                int land = -1;
                for (int q : copies[letter]) {
                    int gap = abs(p - q);
                    int turns = min(gap, r - gap);  // the shorter way round
                    int after = cost[q];
                    int total = turns + 1 + after;
                    if (total < best) {
                        best = total;
                        land = q;  // the copy this cost lands on
                    }
                }
                (void)land;
                row[p] = best;
            }
            cost = row;
        }
        return cost[0];
    }
};
