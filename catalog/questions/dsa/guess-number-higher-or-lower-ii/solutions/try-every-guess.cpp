#include <algorithm>
#include <climits>
using namespace std;

class Solution {
    int cost(int lo, int hi) {
        if (lo == hi) return 0;  // one number left: the guess is right, and free
        int cheapest = INT_MAX;
        for (int x = lo; x <= hi; x++) {
            int below = x > lo ? cost(lo, x - 1) : 0;
            int above = x < hi ? cost(x + 1, hi) : 0;
            int worst = x + max(below, above);  // the number may be on the dearer side
            cheapest = min(cheapest, worst);
        }
        return cheapest;
    }

public:
    int getMoneyAmount(int n) {
        return cost(1, n);
    }
};
