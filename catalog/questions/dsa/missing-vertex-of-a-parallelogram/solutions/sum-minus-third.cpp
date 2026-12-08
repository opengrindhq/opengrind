#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> missingVertex(long long x1, long long y1, long long x2, long long y2, long long x3, long long y3) {
        return {x1 + x3 - x2, y1 + y3 - y2};
    }
};
