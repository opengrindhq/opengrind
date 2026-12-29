#include <vector>
using namespace std;

class Solution {
public:
    int binomialMod(int n, int r, int p) {
        vector<int> row = {1};
        for (int items = 1; items <= n; items++) {
            vector<int> above = row;
            row.assign(items + 1, 1);
            for (int j = 1; j < items; j++) {
                // Leave the newest item and choose j, or take it and choose j - 1.
                row[j] = (above[j] + above[j - 1]) % p;
            }
        }
        return row[r];
    }
};
