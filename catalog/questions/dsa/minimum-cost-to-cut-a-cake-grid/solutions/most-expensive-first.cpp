#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(int m, int n, vector<int>& horizontalCut, vector<int>& verticalCut) {
        vector<int> horizontal = horizontalCut;
        vector<int> vertical = verticalCut;
        sort(horizontal.rbegin(), horizontal.rend());
        sort(vertical.rbegin(), vertical.rend());
        size_t i = 0, j = 0;
        long long rows = 1, cols = 1;
        long long total = 0;
        while (i < horizontal.size() || j < vertical.size()) {
            if (j == vertical.size() || (i < horizontal.size() && horizontal[i] >= vertical[j])) {
                total += (long long)horizontal[i] * cols;
                rows++;
                i++;
            } else {
                total += (long long)vertical[j] * rows;
                cols++;
                j++;
            }
        }
        return (int)total;
    }
};
