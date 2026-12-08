#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToMoveChips(vector<int>& position) {
        int odd = 0;
        for (int p : position) {
            if (p % 2 != 0) {
                odd++;
            }
        }
        return min(odd, (int)position.size() - odd);
    }
};
