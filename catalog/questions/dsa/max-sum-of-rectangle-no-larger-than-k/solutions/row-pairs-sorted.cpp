#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumSubmatrix(vector<vector<int>>& matrix, int k) {
        int rows = matrix.size(), cols = matrix[0].size();
        bool found = false;
        int best = 0;
        for (int top = 0; top < rows; top++) {
            vector<int> sums(cols, 0);
            for (int bottom = top; bottom < rows; bottom++) {
                for (int c = 0; c < cols; c++) sums[c] += matrix[bottom][c];
                // Earlier running totals, kept sorted. 0 is the start, before any column.
                set<int> prefixes;
                prefixes.insert(0);
                int running = 0;
                for (int right = 0; right < cols; right++) {
                    running += sums[right];
                    int need = running - k;  // a smaller earlier total would leave more than k
                    auto it = prefixes.lower_bound(need);  // the first earlier total that is at least need
                    if (it != prefixes.end()) {
                        int candidate = running - *it;
                        if (!found || candidate > best) {
                            best = candidate;
                            found = true;
                        }
                    }
                    prefixes.insert(running);
                }
            }
        }
        return best;
    }
};
