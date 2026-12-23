#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findMissingAndRepeatedValues(vector<vector<int>>& grid) {
        long long size = (long long)grid.size() * grid.size();
        long long total = 0, squares = 0;
        for (auto& row : grid) {
            for (int value : row) {
                total += value;
                squares += (long long)value * value;
            }
        }
        long long expectedTotal = size * (size + 1) / 2;
        long long expectedSquares = size * (size + 1) * (2 * size + 1) / 6;
        long long repeatedMinusMissing = total - expectedTotal;
        long long squaresGap = squares - expectedSquares;  // (repeated - missing) * (repeated + missing)
        long long repeatedPlusMissing = squaresGap / repeatedMinusMissing;  // always exact
        long long repeated = (repeatedMinusMissing + repeatedPlusMissing) / 2;
        long long missing = repeated - repeatedMinusMissing;
        return {(int)repeated, (int)missing};
    }
};
