#include <vector>
using namespace std;

class Solution {
public:
    int maximumGood(vector<vector<int>>& statements) {
        int n = statements.size();
        // Bit j of saysGood[i] is set when person i calls person j good. saysBad works the same way.
        vector<int> saysGood(n, 0), saysBad(n, 0);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (statements[i][j] == 1) saysGood[i] |= 1 << j;
                else if (statements[i][j] == 0) saysBad[i] |= 1 << j;
            }
        }
        int best = 0;
        for (int group = 0; group < (1 << n); group++) {
            int size = __builtin_popcount(group);
            if (size <= best) continue;
            bool ok = true;
            for (int i = 0; i < n && ok; i++) {
                if (group >> i & 1) {
                    // A good person's claims must all hold for this group.
                    int praised = saysGood[i], accused = saysBad[i];
                    int leftOut = praised & ~group;  // called good, but not in the group
                    int letIn = accused & group;  // called bad, but in the group
                    if (leftOut || letIn) ok = false;
                }
            }
            if (ok) best = size;
        }
        return best;
    }
};
