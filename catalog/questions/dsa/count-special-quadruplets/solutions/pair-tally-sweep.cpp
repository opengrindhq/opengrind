#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int countQuadruplets(vector<int>& nums) {
        map<int, int> pairSums;
        int total = 0;
        int n = nums.size();
        for (int c = 0; c < n; c++) {
            if (c >= 2) {
                int b = c - 1;
                for (int a = 0; a < b; a++) {
                    int s = nums[a] + nums[b];
                    pairSums[s]++;
                }
            }
            for (int d = c + 1; d < n; d++) {
                int need = nums[d] - nums[c];
                auto entry = pairSums.find(need);
                int found = entry != pairSums.end() ? entry->second : 0;
                total += found;
            }
        }
        return total;
    }
};
