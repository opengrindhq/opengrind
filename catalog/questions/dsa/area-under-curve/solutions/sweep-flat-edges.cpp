#include <vector>
using namespace std;

class Solution {
public:
    long long areaUnderCurve(vector<int>& xs, vector<int>& ys) {
        long long total = 0;
        for (size_t i = 0; i + 1 < xs.size(); i++) {
            long long width = xs[i + 1] - xs[i];
            long long area = width * ys[i];
            total += area;
        }
        return total;
    }
};
