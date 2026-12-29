#include <algorithm>
using namespace std;

class Solution {
public:
    long long waysToBuyPensPencils(int total, int cost1, int cost2) {
        // Loop over how many of the pricier item you buy; the cheaper item fills whatever money is left.
        long long pricier = max(cost1, cost2), cheaper = min(cost1, cost2);
        long long ways = 0;
        long long spent = 0;
        while (spent <= total) {
            long long left = total - spent;
            long long most = left / cheaper;
            long long choices = most + 1;  // 0, 1, ... up to `most` of the cheaper item
            ways += choices;
            spent += pricier;
        }
        return ways;
    }
};
