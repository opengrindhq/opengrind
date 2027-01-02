#include <unordered_set>
using namespace std;

class Solution {
public:
    int minimumPossibleSum(int n, int target) {
        const long long MOD = 1000000007LL;
        unordered_set<long long> taken;
        long long total = 0;
        long long value = 1;
        while ((long long)taken.size() < n) {
            long long partner = target - value;
            if (!taken.count(partner)) {  // nothing kept so far makes the target with this value
                taken.insert(value);
                total += value;
            }
            value++;
        }
        return (int)(total % MOD);
    }
};
