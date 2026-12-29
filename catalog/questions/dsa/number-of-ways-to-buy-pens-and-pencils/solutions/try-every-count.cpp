using namespace std;

class Solution {
public:
    long long waysToBuyPensPencils(int total, int cost1, int cost2) {
        // Try every pair of counts, one pair at a time, and count the pairs that fit.
        long long ways = 0;
        long long pens = 0;
        while (pens * cost1 <= total) {
            long long pencils = 0;
            long long price = pens * cost1;
            while (price <= total) {
                ways++;
                pencils++;
                price += cost2;
            }
            pens++;
        }
        return ways;
    }
};
