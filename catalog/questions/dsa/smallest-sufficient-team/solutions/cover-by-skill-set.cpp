#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestSufficientTeam(vector<string>& reqSkills, vector<vector<string>>& people) {
        unordered_map<string, int> bit;
        for (int i = 0; i < (int)reqSkills.size(); i++) {
            bit[reqSkills[i]] = 1 << i;
        }
        int full = (1 << (int)reqSkills.size()) - 1;
        // team[mask]: the smallest team found so far that knows exactly the skills in mask.
        vector<vector<int>> team(full + 1);
        vector<bool> reached(full + 1, false);
        reached[0] = true;
        for (int p = 0; p < (int)people.size(); p++) {
            int have = 0;
            for (const string& s : people[p]) {
                have |= bit[s];
            }
            if (have == 0) {
                continue;
            }
            for (int mask = 0; mask <= full; mask++) {
                if (!reached[mask]) {
                    continue;
                }
                int nxt = mask | have;
                vector<int> grown = team[mask];
                grown.push_back(p);
                vector<int> old = team[nxt];
                vector<int> kept = !reached[nxt] || grown.size() < old.size() ? grown : old;
                reached[nxt] = true;
                team[nxt] = kept;
            }
        }
        return team[full];
    }
};
