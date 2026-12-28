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
        for (int t = 0; t + k - 1 < (int)ones.size(); t++) {
            // The candidate runs from the first one of this group to its last one.
            int first = ones[t];
            int last = ones[t + k - 1];
            string cand = s.substr(first, last - first + 1);
            size_t size = cand.size();
            if (best.empty() || size < best.size() || (size == best.size() && cand < best)) {
                best = cand;
            }
        }
        return best;
    }
};
