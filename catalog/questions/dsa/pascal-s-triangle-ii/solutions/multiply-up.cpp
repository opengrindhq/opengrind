#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getRow(int rowIndex) {
        vector<int> row(rowIndex + 1, 1);
        for (int k = 1; k <= rowIndex; k++) {
            int before = row[k - 1];
            int choices = rowIndex - k + 1;
            // The product can pass 32 bits, so it is taken in 64 bits before the exact division.
            long long product = (long long)before * choices;
            int entry = (int)(product / k);
            row[k] = entry;
        }
        return row;
    }
};
