#include <vector>
using namespace std;

class Solution {
public:
    int numTimesAllBlue(vector<int>& flips) {
        int n = flips.size();
        vector<int> row(n + 1, 0);
        int count = 0;
        for (int step = 1; step <= n; step++) {
            int position = flips[step - 1];
            row[position] = 1;
            bool linedUp = true;
            for (int bit = 1; bit <= step; bit++) {
                if (row[bit] == 0) {
                    linedUp = false;
                    break;
                }
            }
            if (linedUp) count++;
        }
        return count;
    }
};
