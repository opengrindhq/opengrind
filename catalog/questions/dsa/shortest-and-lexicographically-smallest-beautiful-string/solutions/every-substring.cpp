#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string shortestBeautifulSubstring(string s, int k) {
        int n = (int)s.size();
        string best;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                string cand = s.substr(start, end - start + 1);
                // Only a substring with exactly k ones counts.
                if (count(cand.begin(), cand.end(), '1') != k) continue;
                size_t size = cand.size();
                if (best.empty() || size < best.size() || (size == best.size() && cand < best)) {
                    best = cand;
                }
            }
        }
        return best;
    }
};
