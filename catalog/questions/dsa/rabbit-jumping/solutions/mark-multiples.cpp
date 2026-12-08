#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int remainingCarrots(int n, vector<int>& factors) {
        vector<bool> eaten(n + 1, false);
        set<int> distinct(factors.begin(), factors.end());
        for (int a : distinct) {
            for (int m = a; m <= n; m += a) {
                eaten[m] = true;
            }
        }
        int left = 0;
        for (int x = 1; x <= n; x++) {
            if (!eaten[x]) left++;
        }
        return left;
    }
};
