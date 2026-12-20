#include <vector>
using namespace std;

class Solution {
public:
    vector<int> productExceptSelf(vector<int>& nums) {
        int n = nums.size();
        vector<int> prefix(n, 1);
        vector<int> suffix(n, 1);
        for (int i = 1; i < n; i++) {
            int j = i - 1;
            prefix[i] = prefix[j] * nums[j];
        }
        for (int i = n - 2; i >= 0; i--) {
            int j = i + 1;
            suffix[i] = suffix[j] * nums[j];
        }
        vector<int> answer(n, 1);
        for (int i = 0; i < n; i++) {
            answer[i] = prefix[i] * suffix[i];
        }
        return answer;
    }
};
