#include <vector>
using namespace std;

class Solution {
public:
    int chalkReplacer(vector<int>& chalk, int k) {
        long long total = 0;
        for (int use : chalk) total += use;
        long long left = k % total;
        for (int i = 0; i < (int)chalk.size(); i++) {
            if (left < chalk[i]) return i;
            left -= chalk[i];
        }
        return -1;
    }
};
