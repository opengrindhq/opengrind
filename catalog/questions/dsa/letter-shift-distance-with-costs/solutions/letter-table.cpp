#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long shiftDistance(string s, string t, vector<int>& nextCost, vector<int>& previousCost) {
        long long best[26][26];
        for (int a = 0; a < 26; a++) {
            long long forward[26] = {0};
            long long backward[26] = {0};
            for (int step = 1; step < 26; step++) {
                forward[step] = forward[step - 1] + nextCost[(a + step - 1) % 26];
                backward[step] = backward[step - 1] + previousCost[(a - step + 1 + 26) % 26];
            }
            for (int b = 0; b < 26; b++) {
                int d = (b - a + 26) % 26;
                best[a][b] = min(forward[d], backward[(26 - d) % 26]);
            }
        }
        long long total = 0;
        for (size_t i = 0; i < s.size(); i++) {
            total += best[s[i] - 'a'][t[i] - 'a'];
        }
        return total;
    }
};
