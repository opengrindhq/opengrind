#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(int m, int n, vector<int>& horizontalCut, vector<int>& verticalCut) {
        vector<int> horizontal = horizontalCut;
        vector<int> vertical = verticalCut;
        sort(horizontal.rbegin(), horizontal.rend());
        sort(vertical.rbegin(), vertical.rend());
        long long hStrips = 1, vStrips = 1;
        long long total = 0;
        size_t i = 0, j = 0;
        while (i < horizontal.size() || j < vertical.size()) {
            if (j == vertical.size() || (i < horizontal.size() && horizontal[i] >= vertical[j])) {
                total += horizontal[i] * vStrips;
                hStrips++;
                i++;
            } else {
                total += vertical[j] * hStrips;
                vStrips++;
                j++;
            }
        }
        return total;
    }
};
