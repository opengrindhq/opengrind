#include <vector>

using namespace std;

class Solution {
public:
    int maxCount(int m, int n, vector<vector<int>>& ops) {
        int minR = m;
        int minC = n;
        // A cell is in every operation when its row number is less than every a and its column number less than every b.
        for (const auto& op : ops) {
            int a = op[0], b = op[1];
            if (a < minR) {
                minR = a;
            }
            if (b < minC) {
                minC = b;
            }
        }
        return minR * minC;
    }
};
