#include <string>
#include <vector>
using namespace std;

class Solution {
    // Can x, rearranged, be level with or later than y at every position?
    bool canBreak(const string& x, const string& y) {
        int n = x.size();
        vector<bool> used(n, false);
        for (int i = 0; i < n; i++) {
            int best = -1;  // the earliest unused letter of x that is not earlier than y[i]
            for (int j = 0; j < n; j++) {
                if (!used[j] && x[j] >= y[i] && (best == -1 || x[j] < x[best])) best = j;
            }
            if (best == -1) return false;
            used[best] = true;
        }
        return true;
    }

public:
    bool checkIfCanBreak(string s1, string s2) {
        return canBreak(s1, s2) || canBreak(s2, s1);
    }
};
