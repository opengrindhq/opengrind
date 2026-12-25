#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numsSameConsecDiff(int n, int k) {
        vector<int> level;
        for (int d = 1; d <= 9; d++) level.push_back(d);
        for (int len = 1; len < n; len++) {
            vector<int> grown;
            for (int value : level) {
                int last = value % 10;
                int up = last + k;
                int down = last - k;
                int options[2] = {up, down};
                for (int i = 0; i < 2; i++) {
                    if (i == 1 && k == 0) continue;  // same digit as the first option
                    int digit = options[i];
                    if (digit >= 0 && digit <= 9) grown.push_back(value * 10 + digit);
                }
            }
            level = grown;
        }
        return level;
    }
};
