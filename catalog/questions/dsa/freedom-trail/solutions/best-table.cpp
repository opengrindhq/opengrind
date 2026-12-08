#include <algorithm>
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
            vector<int> next(r);
            for (int p = 0; p < r; p++) {
                int best = 1000000000;
                for (int q : copies[key[i]]) {
                    int d = abs(p - q);
                    d = min(d, r - d);
                    best = min(best, d + 1 + cost[q]);
                }
                next[p] = best;
            }
            cost = next;
        }
        return cost[0];
    }
};
