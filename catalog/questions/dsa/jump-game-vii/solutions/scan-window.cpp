#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canReach(string s, int minJump, int maxJump) {
        int n = s.size();
        vector<bool> reachable(n, false);
        reachable[0] = true;
        for (int i = 1; i < n; i++) {
            // A jump to i can start at any position from start to end. While end is negative, there is none.
            int start = max(0, i - maxJump);
            int end = i - minJump;
            if (s[i] == '1') continue;
            for (int j = start; j <= end; j++) {
                if (reachable[j]) {
                    reachable[i] = true;
                    break;
                }
            }
        }
        return reachable[n - 1];
    }
};
