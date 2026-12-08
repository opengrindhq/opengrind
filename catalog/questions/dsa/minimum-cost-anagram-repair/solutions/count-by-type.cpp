#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minRepairCost(string s, string t) {
        vector<int> sl(26, 0), tl(26, 0);
        for (char c : s) sl[c - 'a']++;
        for (char c : t) tl[c - 'a']++;
        for (int i = 0; i < 26; i++) {
            int same = min(sl[i], tl[i]);
            sl[i] -= same;
            tl[i] -= same;
        }
        int sVow = 0, sCon = 0, tVow = 0, tCon = 0;
        for (int i = 0; i < 26; i++) {
            char c = 'a' + i;
            bool vowel = (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u');
            if (vowel) {
                sVow += sl[i];
                tVow += tl[i];
            } else {
                sCon += sl[i];
                tCon += tl[i];
            }
        }
        int m = sVow + sCon;
        int cross = min(sVow, tCon) + min(sCon, tVow);
        return 2 * m - cross;
    }
};
