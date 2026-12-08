#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxNumberOfBalloons(string text) {
        int cnt[26] = {0};
        for (char ch : text) {
            cnt[ch - 'a']++;
        }
        // One copy needs one b, a and n, and two l and two o. The letter that runs out first sets the limit.
        return min({cnt['b' - 'a'], cnt['a' - 'a'], cnt['n' - 'a'], cnt['l' - 'a'] / 2, cnt['o' - 'a'] / 2});
    }
};
