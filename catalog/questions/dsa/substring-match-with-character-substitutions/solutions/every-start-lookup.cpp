#include <set>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool matchWithSubstitutions(string s, string sub, vector<vector<char>>& mappings) {
        set<pair<char, char>> allowed;
        for (auto& pr : mappings) allowed.insert({pr[0], pr[1]});
        int m = sub.size();
        for (int start = 0; start + m <= (int)s.size(); start++) {
            bool fits = true;
            for (int k = 0; k < m && fits; k++) {
                char got = s[start + k];
                if (got != sub[k] && !allowed.count({sub[k], got})) fits = false;
            }
            if (fits) return true;
        }
        return false;
    }
};
