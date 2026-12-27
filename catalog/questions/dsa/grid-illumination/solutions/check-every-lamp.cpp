#include <cstdlib>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> gridIllumination(int n, vector<vector<int>>& lamps, vector<vector<int>>& queries) {
        set<pair<long long, long long>> active;  // a set, so a lamp listed twice is one lamp
        for (auto& lamp : lamps) active.insert({lamp[0], lamp[1]});
        vector<int> answer;
        for (auto& query : queries) {
            long long r = query[0], c = query[1];
            int lit = 0;
            for (auto& [lr, lc] : active) {
                if (lr == r || lc == c || lr - lc == r - c || lr + lc == r + c) {
                    lit = 1;
                    break;
                }
            }
            answer.push_back(lit);
            // Keep only the lamps more than one step away from the query cell.
            for (auto lamp = active.begin(); lamp != active.end();) {
                if (llabs(lamp->first - r) > 1 || llabs(lamp->second - c) > 1) ++lamp;
                else lamp = active.erase(lamp);
            }
        }
        return answer;
    }
};
