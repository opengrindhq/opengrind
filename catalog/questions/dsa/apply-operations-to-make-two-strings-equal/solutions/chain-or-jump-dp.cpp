#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(string s1, string s2, int x) {
        vector<int> diffs;
        for (int i = 0; i < (int)s1.size(); i++) {
            if (s1[i] != s2[i]) diffs.push_back(i);
        }
        int k = (int)diffs.size();
        if (k % 2 == 1) return -1;
        int pairs = k / 2;
        int bill = pairs * x;  // every pair cleared by a flip costing x
        // saving[j]: the most taken off the bill using only the first j differences.
        vector<int> saving(k + 1, 0);
        for (int j = 2; j <= k; j++) {
            int left = diffs[j - 2];
            int right = diffs[j - 1];
            int gap = right - left;
            int refund = max(0, x - gap);
            int joined = saving[j - 2] + refund;
            int skipped = saving[j - 1];
            int most = max(skipped, joined);
            saving[j] = most;
        }
        return bill - saving[k];
    }
};
