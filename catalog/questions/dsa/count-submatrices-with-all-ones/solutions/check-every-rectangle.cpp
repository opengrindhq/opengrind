#include <vector>
using namespace std;

class Solution {
public:
    int numSubmat(vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        // ones[i][j]: how many 1s lie above row i and left of column j.
        vector<vector<int>> ones(m + 1, vector<int>(n + 1, 0));
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                ones[i + 1][j + 1] = mat[i][j] + ones[i][j + 1] + ones[i + 1][j] - ones[i][j];
            }
        }
        int total = 0;
        for (int top = 0; top < m; top++) {
            for (int bottom = top; bottom < m; bottom++) {
                vector<int>& above = ones[top];
                vector<int>& below = ones[bottom + 1];
                int tall = bottom - top + 1;
                int found = 0;  // all-ones rectangles covering exactly the rows from top to bottom
                for (int left = 0; left < n; left++) {
                    for (int right = left; right < n; right++) {
                        // The 1s inside a rectangle are four lookups. It is full when they equal its area.
                        int inside = below[right + 1] - above[right + 1] - below[left] + above[left];
                        if (inside == tall * (right - left + 1)) found++;
                    }
                }
                total += found;
            }
        }
        return total;
    }
};
