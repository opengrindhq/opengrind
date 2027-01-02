#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int kthLargestValue(vector<vector<int>>& matrix, int k) {
        int n = matrix[0].size();
        vector<int> above(n + 1, 0);
        vector<int> values;
        for (auto& row : matrix) {
            vector<int> here(n + 1, 0);
            for (int j = 1; j <= n; j++) {
                int up = above[j];
                int left = here[j - 1];
                int shared = above[j - 1]; // the block inside both rectangles
                int cell = row[j - 1];
                // up ^ left cancels the shared block, so XOR it back in once.
                here[j] = up ^ left ^ shared ^ cell;
            }
            values.insert(values.end(), here.begin() + 1, here.end());
            above = here;
        }
        sort(values.begin(), values.end(), greater<int>());
        return values[k - 1];
    }
};
