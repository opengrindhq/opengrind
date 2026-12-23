#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minFlips(string s) {
        int n = s.size();
        int best = n;
        for (int r = 0; r < n; r++) {
            string t = s.substr(r) + s.substr(0, r);
            // differ is the flips to reach 0101...; every other position differs from 1010...
            int differ = 0;
            for (int i = 0; i < n; i++) {
                if (t[i] != '0' + i % 2) differ++;
            }
            int other = n - differ;
            best = min(best, min(differ, other));
        }
        return best;
    }
};
