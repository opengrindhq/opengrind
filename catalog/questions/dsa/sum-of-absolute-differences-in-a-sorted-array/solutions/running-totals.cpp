#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getSumAbsoluteDifferences(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        for (int x : nums) total += x;
        vector<int> result(n);
        long long leftSum = 0;
        for (int i = 0; i < n; i++) {
            long long x = nums[i];
            long long rightSum = total - leftSum - x;
            long long value = (long long)i * x - leftSum + rightSum - (long long)(n - i - 1) * x;
            result[i] = (int)value;
            leftSum += x;
        }
        return result;
    }
};
