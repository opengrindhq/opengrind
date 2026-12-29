#include <algorithm>
#include <string>
using namespace std;

class Solution {
    int countPieces(const string& s, int k) {
        int n = s.size(), pieces = 0, i = 0;
        while (i < n) {
            pieces++;
            int seen = 0, size = 0;  // the letters of this piece, one bit each, and how many
            while (i < n && ((seen >> (s[i] - 'a') & 1) || size < k)) {
                if (!(seen >> (s[i] - 'a') & 1)) size++;
                seen |= 1 << (s[i] - 'a');
                i++;
            }
        }
        return pieces;
    }

public:
    int maxPartitionsAfterOperations(string s, int k) {
        int best = countPieces(s, k);
        for (int p = 0; p < (int)s.size(); p++) {
            char kept = s[p];
            for (char c = 'a'; c <= 'z'; c++) {
                if (c == kept) continue;
                s[p] = c;
                best = max(best, countPieces(s, k));
            }
            s[p] = kept;
        }
        return best;
    }
};
