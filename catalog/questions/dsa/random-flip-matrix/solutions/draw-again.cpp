#include <random>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(int m, int n) : rows(m), cols(n), rng(random_device{}()) {}

    vector<int> flip() {
        uniform_int_distribution<int> pickRow(0, rows - 1);
        uniform_int_distribution<int> pickCol(0, cols - 1);
        // Draw until the cell is still 0. insert says whether the cell was new.
        for (int draws = 1; ; draws++) {
            int row = pickRow(rng);
            int col = pickCol(rng);
            if (taken.insert(row * cols + col).second) {
                return {row, col};
            }
        }
    }

    void reset() {
        taken.clear();
    }

private:
    int rows;
    int cols;
    unordered_set<int> taken;
    mt19937 rng;
};
