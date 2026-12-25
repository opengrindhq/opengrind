#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDeletions(string s) {
        int n = (int)s.size();
        // bBefore[k] counts the b's in the first k letters.
        vector<int> bBefore(n + 1, 0);
        for (int i = 0; i < n; i++) {
            bBefore[i + 1] = bBefore[i] + (s[i] == 'b' ? 1 : 0);
        }
        // aAfter[k] counts the a's from position k to the end.
        vector<int> aAfter(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            aAfter[i] = aAfter[i + 1] + (s[i] == 'a' ? 1 : 0);
        }
        int best = n;
        for (int split = 0; split <= n; split++) {
            int bLeft = bBefore[split];
            int aRight = aAfter[split];
            int cost = bLeft + aRight;
            best = min(best, cost);
        }
        return best;
    }
};
