#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isKPalindrome(string s, int k) {
        int n = s.size();
        // nextRow[j]: the most letters we can keep from the piece s[i + 1..j]. An empty piece keeps 0.
        vector<int> nextRow(n, 0);
        for (int i = n - 1; i >= 0; i--) {
            char first = s[i];
            vector<int> cur(n, 0);
            cur[i] = 1;
            for (int j = i + 1; j < n; j++) {
                char last = s[j];
                int inside = nextRow[j - 1], below = nextRow[j], left = cur[j - 1];
                if (first == last) {
                    // Keep both ends around the best of the piece between them.
                    cur[j] = inside + 2;
                } else {
                    // Both ends can't stay: drop the first (below) or the last (left).
                    cur[j] = max(below, left);
                }
            }
            nextRow = cur;
        }
        int kept = nextRow[n - 1];
        int removed = n - kept;
        return removed <= k;
    }
};
