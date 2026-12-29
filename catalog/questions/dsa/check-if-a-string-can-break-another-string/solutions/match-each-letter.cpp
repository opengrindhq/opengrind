#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkIfCanBreak(string s1, string s2) {
        int n = s1.size();
        // Can x, rearranged, be level with or later than y at every position? Try both directions.
        for (int way = 0; way < 2; way++) {
            const string& x = way == 0 ? s1 : s2;
            const string& y = way == 0 ? s2 : s1;
            vector<bool> used(n, false);
            int matched = 0;
            for (int i = 0; i < n; i++) {
                int best = -1;  // the earliest unused letter of x that is not earlier than y[i]
                for (int j = 0; j < n; j++) {
                    if (!used[j] && x[j] >= y[i] && (best == -1 || x[j] < x[best])) best = j;
                }
                if (best == -1) break;
                used[best] = true;
                matched++;
            }
            if (matched == n) return true;
        }
        return false;
    }
};
