#include <algorithm>
using namespace std;

class Solution {
public:
    int getMaximumGenerated(int n) {
        int best = 0;
        for (int k = 0; k <= n; k++) best = max(best, value(k));
        return best;
    }

private:
    int value(int k) {
        if (k <= 1) return k;  // indexes 0 and 1 hold 0 and 1
        int half = k / 2;
        int total;
        if (k % 2 == 0) {
            total = value(half);
        } else {
            int after = half + 1;
            int first = value(half);
            int second = value(after);
            total = first + second;
        }
        return total;
    }
};
