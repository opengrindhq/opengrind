#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxStoppages(vector<vector<int>>& trains, int platforms) {
        vector<vector<pair<int, int>>> byPlatform(platforms + 1);
        for (auto& t : trains) {
            byPlatform[t[2]].push_back(make_pair(t[1], t[0]));
        }
        int total = 0;
        for (auto& pairs : byPlatform) {
            sort(pairs.begin(), pairs.end());
            int lastEnd = -1;
            for (auto& p : pairs) {
                if (p.second >= lastEnd) {
                    total++;
                    lastEnd = p.first;
                }
            }
        }
        return total;
    }
};
