#include <string>
#include <vector>
using namespace std;

class Solution {
    // The position of the smallest unused letter of one case, or -1 if there is none.
    int smallestLeft(const string& s, const vector<bool>& used, bool wantLower) {
        int best = -1;
        for (int j = 0; j < (int)s.size(); j++) {
            bool isLower = s[j] >= 'a' && s[j] <= 'z';
            if (used[j] || isLower != wantLower) continue;
            if (best == -1 || s[j] < s[best]) best = j;
        }
        return best;
    }

public:
    string sortAlternating(string s) {
        vector<bool> used(s.size(), false);
        string out;
        for (int place = 0; place < (int)s.size(); place++) {
            bool wantLower = place % 2 == 0;
            int wanted = smallestLeft(s, used, wantLower);
            // No letter of the wanted case is left, so take one of the other case.
            int pick = wanted != -1 ? wanted : smallestLeft(s, used, !wantLower);
            used[pick] = true;
            out += s[pick];
        }
        return out;
    }
};
