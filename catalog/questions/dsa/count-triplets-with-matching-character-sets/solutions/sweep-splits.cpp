#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long countMatchingTriplets(string s) {
        int n = s.size();
        // For a piece starting at m: each letter set it can have, with how many ends give that set.
        vector<vector<pair<int, long long>>> rightChains(n);
        int first[26];
        fill(first, first + 26, -1);
        for (int m = n - 1; m >= 1; m--) {
            first[s[m] - 'a'] = m;
            vector<int> pos;
            for (int c = 0; c < 26; c++) {
                if (first[c] >= 0) pos.push_back(first[c]);
            }
            sort(pos.begin(), pos.end());
            int mask = 0;
            for (size_t t = 0; t < pos.size(); t++) {
                mask |= 1 << (s[pos[t]] - 'a');
                int end = t + 1 < pos.size() ? pos[t + 1] : n;
                rightChains[m].push_back({mask, end - pos[t]});
            }
        }
        long long total = 0;
        int last[26];
        fill(last, last + 26, -1);
        for (int m = 1; m < n; m++) {
            last[s[m - 1] - 'a'] = m - 1;
            vector<int> pos;
            for (int c = 0; c < 26; c++) {
                if (last[c] >= 0) pos.push_back(last[c]);
            }
            sort(pos.begin(), pos.end());
            int mask = 0;
            for (int a = (int)pos.size() - 1; a >= 0; a--) {
                int p = pos[a];
                mask |= 1 << (s[p] - 'a');
                int before = a > 0 ? pos[a - 1] : -1;
                for (auto &entry : rightChains[m]) {
                    if (entry.first == mask) total += (long long)(p - before) * entry.second;
                }
            }
        }
        return total;
    }
};
