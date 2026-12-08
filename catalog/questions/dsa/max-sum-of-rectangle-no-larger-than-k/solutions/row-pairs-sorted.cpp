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
                // Running totals across the columns, kept sorted.
                set<int> prefixes;
                prefixes.insert(0);
                int running = 0;
                for (int value : sums) {
                    running += value;
                    auto it = prefixes.lower_bound(running - k);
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
