#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getSumAbsoluteDifferences(vector<int>& nums) {
        int n = nums.size();
        vector<int> result(n);
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            int total = 0;
            for (int y : nums) {
                total += abs(x - y);
            }
            result[i] = total;
        }
        return result;
    }
};
