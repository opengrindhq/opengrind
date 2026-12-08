#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool splitArrayWithEqualSums(vector<int>& nums) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int index = 0; index < n; index++) {
            prefix[index + 1] = prefix[index] + nums[index];
        }
        long long total = prefix[n];
        for (int mid = 3; mid < n - 3; mid++) {
            unordered_set<long long> leftSums;
            for (int left = 1; left < mid - 1; left++) {
                if (prefix[left] == prefix[mid] - prefix[left + 1]) {
                    leftSums.insert(prefix[left]);
                }
            }
            if (leftSums.empty()) continue;
            for (int right = mid + 2; right < n - 1; right++) {
                long long third = prefix[right] - prefix[mid + 1];
                long long fourth = total - prefix[right + 1];
                if (third == fourth && leftSums.count(third)) return true;
            }
        }
        return false;
    }
};
