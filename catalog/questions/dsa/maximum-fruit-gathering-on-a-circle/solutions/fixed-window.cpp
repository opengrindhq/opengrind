#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFruit(vector<int>& fruits, int seconds) {
        int n = fruits.size();
        int k = min(seconds, n);
        if (k == 0) return 0;
        int total = 0;
        for (int i = 0; i < k; i++) total += fruits[i];
        int best = total;
        for (int start = 1; start < n; start++) {
            total += fruits[(start + k - 1) % n] - fruits[start - 1];
            best = max(best, total);
        }
        return best;
    }
};
