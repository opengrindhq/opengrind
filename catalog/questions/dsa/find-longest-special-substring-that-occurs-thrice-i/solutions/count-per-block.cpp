#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumLength(string s) {
        int n = s.size();
        // counts[letter][k]: places where a piece of k copies of that letter starts, summed over every stretch of it.
        vector<vector<int>> counts(26, vector<int>(n + 1, 0));
        int start = 0;
        while (start < n) {
            int end = start;
            while (end < n && s[end] == s[start]) end++;
            int block = end - start;
            vector<int>& table = counts[s[start] - 'a'];
            // A stretch of length `block` holds block - k + 1 pieces of length k, overlaps included.
            for (int k = 1; k <= block; k++) table[k] += block - k + 1;
            start = end;
        }
        int best = -1;
        for (const vector<int>& table : counts) {
            for (int k = n; k >= 1; k--) {
                if (table[k] >= 3) {
                    best = max(best, k);
                    break;
                }
            }
        }
        return best;
    }
};
