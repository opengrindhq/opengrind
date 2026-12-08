#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxRiders(vector<int>& low, vector<int>& high) {
        int n = low.size();
        vector<int> diff(n + 1, 0);
        for (int i = 0; i < n; i++) {
            if (low[i] > n - 1) continue;
            diff[low[i]]++;
            diff[min(high[i], n - 1) + 1]--;
        }
        int cover = 0, best = 0;
        for (int v = 0; v < n; v++) {
            cover += diff[v];
            if (cover >= v + 1) best = v + 1;
        }
        return best;
    }
};
