#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfArithmeticSlices(vector<int>& nums) {
        int n = nums.size();
        vector<unordered_map<long long, long long>> ways(n);
        long long total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                long long d = (long long)nums[i] - nums[j];
                long long extend = 0;
                auto it = ways[j].find(d);
                if (it != ways[j].end()) {
                    extend = it->second;
                }
                total += extend;
                ways[i][d] += extend + 1;
            }
        }
        return (int)total;
    }
};
