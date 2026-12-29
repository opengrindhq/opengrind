#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxRemovalScore(string s) {
        int n = s.size();
        int full = 1 << n;
        vector<int> size(full, 0);
        vector<bool> pal(full, false);
        for (int mask = 1; mask < full; mask++) {
            string chars;
            for (int i = 0; i < n; i++)
                if ((mask >> i) & 1) chars += s[i];
            size[mask] = chars.size();
            pal[mask] = chars == string(chars.rbegin(), chars.rend());
        }
        vector<int> best(full, 0);
        for (int mask = 1; mask < full; mask++) {
            int low = mask & -mask;  // the first letter still here: some piece has to take it
            int rest = mask ^ low;
            int result = 0;
            int sub = rest;
            while (true) {
                int piece = sub | low;
                int left = mask ^ piece;
                if (pal[piece]) {
                    int total = size[piece] * size[piece] + best[left];
                    result = max(result, total);
                }
                if (sub == 0) break;
                sub = (sub - 1) & rest;
            }
            best[mask] = result;
        }
        return best[full - 1];
    }
};
