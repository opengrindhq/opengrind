#include <vector>
using namespace std;

class Solution {
public:
    long long countRisingQuadruplets(vector<int>& nums) {
        int n = nums.size();
        // above[u]: how many values above u still sit after the current position.
        vector<long long> above(n + 1, 0);
        vector<int> still(n + 1, 1);
        still[0] = 0;
        still[nums[0]] = 0;
        long long run = 0;
        for (int u = n; u >= 0; u--) {
            above[u] = run;
            run += still[u];
        }
        long long total = 0;
        for (int k = 0; k < n; k++) {
            int v = nums[k];
            if (k >= 1) {
                for (int u = 0; u < v; u++) above[u]--;
            }
            if (k < 2) continue;
            long long smallerBefore = 0;
            for (int j = 0; j < k; j++) {
                if (nums[j] > v) {
                    total += smallerBefore * above[nums[j]];
                } else {
                    smallerBefore++;
                }
            }
        }
        return total;
    }
};
