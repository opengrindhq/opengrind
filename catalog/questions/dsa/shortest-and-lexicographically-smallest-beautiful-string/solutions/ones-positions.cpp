#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shortestBeautifulSubstring(string s, int k) {
        vector<int> ones;
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] == '1') ones.push_back(i);
        }
        string best;
        bool found = false;
        for (int t = 0; t + k - 1 < (int)ones.size(); t++) {
            // The candidate runs from the first one of this window to its last one.
            string cand = s.substr(ones[t], ones[t + k - 1] - ones[t] + 1);
            if (!found || cand.size() < best.size() || (cand.size() == best.size() && cand < best)) {
                best = cand;
                found = true;
            }
        }
        return best;
    }
};
