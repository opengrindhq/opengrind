#include <algorithm>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int maximumLength(string s) {
        int n = s.size();
        int best = -1;
        unordered_set<string> counted;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j <= n; j++) {
                string piece = s.substr(i, j - i);
                int size = piece.size();
                if (count(piece.begin(), piece.end(), piece[0]) != size || counted.count(piece)) continue;
                counted.insert(piece);
                // Count every place the piece starts, overlaps included: one copy each.
                int copies = 0;
                for (int p = 0; p <= n - size; p++) {
                    if (s.compare(p, size, piece) == 0) copies++;
                }
                if (copies >= 3) best = max(best, size);
            }
        }
        return best;
    }
};
