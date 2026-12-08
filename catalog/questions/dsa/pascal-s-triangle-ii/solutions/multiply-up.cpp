#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getRow(int rowIndex) {
        vector<int> row(rowIndex + 1, 1);
        for (int k = 1; k <= rowIndex; k++) {
            // The product can pass 32 bits, so it is taken in 64 bits before the exact division.
            row[k] = (int)((long long)row[k - 1] * (rowIndex - k + 1) / k);
        }
        return row;
    }
};
