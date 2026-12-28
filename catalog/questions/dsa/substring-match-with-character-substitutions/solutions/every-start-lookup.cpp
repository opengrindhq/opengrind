#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool matchWithSubstitutions(string s, string sub, vector<vector<char>>& mappings) {
        unordered_set<int> allowed;
        for (auto& pr : mappings) allowed.insert(pr[0] << 16 | pr[1]);
        int m = sub.size();
        for (int start = 0; start + m <= (int)s.size(); start++) {
            bool fits = true;
            for (int k = 0; k < m && fits; k++) {
                char want = sub[k], got = s[start + k];
                fits = got == want || allowed.count(want << 16 | got);
            }
            if (fits) return true;
        }
        return false;
    }
};
