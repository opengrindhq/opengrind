#include <vector>
using namespace std;

class Solution {
public:
    int findFakeCoin(vector<int>& prefixSums) {
        for (int i = 0; i < (int)prefixSums.size(); i++) {
            int total = prefixSums[i];
            if (total == i) return i;
        }
        return -1;
    }
};
