#include <vector>
using namespace std;

class Solution {
public:
    int totalHammingDistance(vector<int>& nums) {
        int n = nums.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int diff = nums[i] ^ nums[j];  // a 1 in every place where the two numbers differ
                int distance = __builtin_popcount(diff);
                total += distance;
            }
        }
        return total;
    }
};
