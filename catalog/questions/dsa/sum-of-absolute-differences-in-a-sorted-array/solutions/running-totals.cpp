#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getSumAbsoluteDifferences(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        for (int x : nums) total += x;
        long long leftSum = 0; // everything before position i
        vector<int> result(n);
        for (int i = 0; i < n; i++) {
            long long x = nums[i];
            long long rightSum = total - leftSum - x; // everything after position i
            long long leftCount = i;
            long long rightCount = n - i - 1;
            long long leftBlock = leftCount * x;
            long long rightBlock = rightCount * x;
            long long leftPart = leftBlock - leftSum;    // no value before i is above x
            long long rightPart = rightSum - rightBlock; // no value after i is below x
            result[i] = (int)(leftPart + rightPart);
            leftSum += x;
        }
        return result;
    }
};
