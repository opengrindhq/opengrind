#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isTransformable(string s, string t) {
        vector<vector<int>> pos(10);
        for (int i = 0; i < (int)s.size(); i++) pos[s[i] - '0'].push_back(i);
        vector<int> used(10, 0);
        for (char ch : t) {
            int d = ch - '0';
            if (used[d] == (int)pos[d].size()) return false;
            int p = pos[d][used[d]];
            for (int smaller = 0; smaller < d; smaller++) {
                if (used[smaller] < (int)pos[smaller].size() && pos[smaller][used[smaller]] < p) return false;
            }
            used[d]++;
        }
        return true;
    }
};
