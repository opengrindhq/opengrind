#include <vector>
using namespace std;

class Solution {
public:
    bool makesquare(vector<int>& matchsticks) {
        long long total = 0;
        for (int m : matchsticks) {
            total += m;
        }
        if (total % 4 != 0) {
            return false;
        }
        long long side = total / 4;
        vector<long long> sides(4, 0);
        return place(matchsticks, sides, side, 0);
    }

private:
    bool place(vector<int>& matchsticks, vector<long long>& sides, long long side, int i) {
        if (i == (int)matchsticks.size()) {
            for (long long length : sides) {
                if (length != side) {
                    return false;
                }
            }
            return true;
        }
        for (int k = 0; k < 4; k++) {
            sides[k] += matchsticks[i];
            if (place(matchsticks, sides, side, i + 1)) {
                return true;
            }
            sides[k] -= matchsticks[i];
        }
        return false;
    }
};
