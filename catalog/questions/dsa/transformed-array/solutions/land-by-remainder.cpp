#include <vector>
using namespace std;

class Solution {
public:
    vector<int> constructTransformedArray(vector<int>& nums) {
        int n = nums.size();
        vector<int> result(n);
        for (int i = 0; i < n; i++) {
            int reach = i + nums[i];  // where the move ends if the array never wrapped
            // Adding n before the second remainder keeps the landing position non-negative.
            int landing = (reach % n + n) % n;
            result[i] = nums[landing];
        }
        return result;
    }
};
