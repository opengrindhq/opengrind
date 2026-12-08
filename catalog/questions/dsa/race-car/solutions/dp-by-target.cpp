#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int racecar(int target) {
        vector<int> best(target + 1, 0);
        for (int i = 1; i <= target; i++) {
            int k = 0;
            while ((1 << k) <= i) k++;
            if (i == (1 << k) - 1) {
                best[i] = k;
                continue;
            }
            best[i] = k + 1 + best[(1 << k) - 1 - i];
            for (int j = 0; j < k - 1; j++) {
                int back = (1 << (k - 1)) - (1 << j);
                best[i] = min(best[i], k + j + 1 + best[i - back]);
            }
        }
        return best[target];
    }
};
