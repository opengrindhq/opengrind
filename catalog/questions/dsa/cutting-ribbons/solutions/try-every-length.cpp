#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<int>& ribbons, int k) {
        // From the longest ribbon down: the first length that gives k pieces is the longest that does.
        for (int x = *max_element(ribbons.begin(), ribbons.end()); x > 0; x--) {
            long long total = 0;
            for (int r : ribbons) total += r / x;
            if (total >= k) return x;
        }
        return 0;
    }
};
