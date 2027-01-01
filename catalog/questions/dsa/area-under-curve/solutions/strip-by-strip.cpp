#include <vector>
using namespace std;

class Solution {
public:
    long long areaUnderCurve(vector<int>& xs, vector<int>& ys) {
        long long total = 0;
        size_t i = 0;
        for (int x = xs.front(); x < xs.back(); x++) {
            // Step past every edge that ends at or before this strip.
            while (xs[i + 1] <= x) {
                i++;
            }
            int height = ys[i];
            total += height;
        }
        return total;
    }
};
