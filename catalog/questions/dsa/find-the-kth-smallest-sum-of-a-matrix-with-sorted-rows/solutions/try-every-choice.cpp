#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int kthSmallest(vector<vector<int>>& mat, int k) {
        int m = mat.size();
        vector<int> choice(m, 0);  // the position picked in each row
        priority_queue<int> kept;  // the smallest sums so far, the largest of them on top
        int largest = 0;
        while (true) {
            int total = 0;
            for (int r = 0; r < m; r++) total += mat[r][choice[r]];
            kept.push(total);
            if ((int)kept.size() > k) kept.pop();  // one too many: drop the largest
            largest = kept.top();

            // Move to the next choice: the last row changes fastest.
            int r = m - 1;
            while (r >= 0 && choice[r] == (int)mat[r].size() - 1) choice[r--] = 0;
            if (r < 0) return largest;
            choice[r]++;
        }
    }
};
