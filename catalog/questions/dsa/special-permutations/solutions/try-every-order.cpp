#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int specialPerm(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = (int)nums.size();
        long long total = 0;
        vector<int> order = nums;
        sort(order.begin(), order.end());
        do {
            bool special = true;
            for (int at = 0; at + 1 < n; at++) {
                int a = order[at], b = order[at + 1];
                if (a % b != 0 && b % a != 0) {
                    special = false;
                    break;
                }
            }
            if (special) total++;
        } while (next_permutation(order.begin(), order.end()));
        return (int)(total % MOD);
    }
};
