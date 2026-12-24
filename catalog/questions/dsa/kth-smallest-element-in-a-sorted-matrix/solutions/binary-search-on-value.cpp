#include <vector>
using namespace std;

class Solution {
public:
    int kthSmallest(vector<vector<int>>& matrix, int k) {
        int n = matrix.size();
        int lo = matrix[0][0];
        int hi = matrix[n - 1][n - 1];
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int count = countAtMost(matrix, mid);
            if (count >= k) {
                hi = mid;  // mid may be the answer
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }

private:
    int countAtMost(vector<vector<int>>& matrix, int x) {
        int n = matrix.size();
        int total = 0;
        int c = n - 1;  // never moves back right: the rows below hold no smaller cells
        for (int r = 0; r < n; ++r) {
            while (c >= 0 && matrix[r][c] > x) {
                --c;
            }
            total += c + 1;
        }
        return total;
    }
};
