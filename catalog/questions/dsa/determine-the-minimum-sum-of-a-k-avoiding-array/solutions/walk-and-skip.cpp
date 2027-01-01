#include <unordered_set>
using namespace std;

class Solution {
public:
    int minimumSum(int n, int k) {
        unordered_set<int> taken;
        int total = 0;
        int need = n;
        int x = 1;
        while (need > 0) {
            int partner = k - x; // the only number that adds up to k with x
            if (!taken.count(partner)) {
                taken.insert(x);
                total += x;
                need--;
            }
            x++;
        }
        return total;
    }
};
