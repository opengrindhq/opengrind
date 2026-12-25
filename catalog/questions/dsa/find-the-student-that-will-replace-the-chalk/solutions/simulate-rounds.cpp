#include <vector>
using namespace std;

class Solution {
public:
    int chalkReplacer(vector<int>& chalk, int k) {
        // Walk the class one student at a time, starting over after every full trip.
        while (true) {
            for (int i = 0; i < (int)chalk.size(); i++) {
                int use = chalk[i];
                if (k < use) return i;
                k -= use;
            }
        }
    }
};
