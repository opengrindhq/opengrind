#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxMatrixSum(vector<vector<int>>& matrix) {
        long long total = 0;
        int negatives = 0;
        int smallest = INT_MAX;
        for (const auto& row : matrix) {
            for (int x : row) {
                int size = abs(x);
                total += size;
                if (x < 0) {
                    negatives++;
                }
                smallest = min(smallest, size);
            }
        }
        // Each move flips two cells, so the count of negatives keeps its parity. An odd count leaves one
        // negative cell, and it is best to leave it on the smallest cell.
        if (negatives % 2 == 0) {
            return total;
        }
        return total - 2LL * smallest;
    }
};
