#include <algorithm>
using namespace std;

class Solution {
public:
    long long waysToBuyPensPencils(int total, int cost1, int cost2) {
        // Loop over how many of the pricier item you buy; the cheaper item fills whatever money is left.
        long long pricier = max(cost1, cost2), cheaper = min(cost1, cost2);
        long long ways = 0;
        for (long long spent = 0; spent <= total; spent += pricier) {
            ways += (total - spent) / cheaper + 1;
        }
        return ways;
    }
};
