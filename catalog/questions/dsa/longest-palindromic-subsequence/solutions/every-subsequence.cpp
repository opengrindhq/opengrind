#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindromeSubseq(string s) {
        int n = (int)s.size();
        int best = 0;
        // Each bit of mask says whether that letter of s is kept.
        for (long long mask = 0; mask < (1LL << n); mask++) {
            vector<int> picked;
            string kept;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    picked.push_back(i);
                    kept += s[i];
                }
            }
            string backwards(kept.rbegin(), kept.rend());
            if (kept == backwards && (int)kept.size() > best) {
                best = (int)kept.size();
            }
        }
        return best;
    }
};
