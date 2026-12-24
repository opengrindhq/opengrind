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
        int ahead = 0;  // how many positions from start to end are reachable
        for (int i = 1; i < n; i++) {
            int start = max(0, i - maxJump);
            int end = i - minJump;
            if (end >= 0 && reachable[end]) ahead++;
            if (start > 0 && reachable[start - 1]) ahead--;
            reachable[i] = s[i] == '0' && ahead > 0;
        }
        return reachable[n - 1];
    }
};
