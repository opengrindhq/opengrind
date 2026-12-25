#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(vector<int>& nums) {
        int n = nums.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int a = nums[i] - 1;
                int b = nums[j] - 1;
                int product = a * b;
                best = max(best, product);
            }
        }
        return best;
    }
};
