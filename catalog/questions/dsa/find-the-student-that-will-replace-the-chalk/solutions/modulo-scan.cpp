#include <vector>
using namespace std;

class Solution {
public:
    int chalkReplacer(vector<int>& chalk, int k) {
        long long trip = 0;
        for (int use : chalk) trip += use;
        long long left = k % trip;
        for (int i = 0; i < (int)chalk.size(); i++) {
            if (left < chalk[i]) return i;
            left -= chalk[i];
        }
        return -1;
    }
};
