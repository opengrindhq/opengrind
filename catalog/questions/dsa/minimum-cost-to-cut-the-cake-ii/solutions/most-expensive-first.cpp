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
            long long price, pieces;
            if (j == vertical.size() || (i < horizontal.size() && horizontal[i] >= vertical[j])) {
                // A horizontal line is cut once in every vertical strip.
                price = horizontal[i];
                pieces = vStrips;
                hStrips++;
                i++;
            } else {
                // A vertical line is cut once in every horizontal strip.
                price = vertical[j];
                pieces = hStrips;
                vStrips++;
                j++;
            }
            long long cost = price * pieces;
            total += cost;
        }
        return total;
    }
};
