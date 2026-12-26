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
        for (int left = 1; left < n; left++) {
            for (int mid = left + 2; mid < n; mid++) {
                for (int right = mid + 2; right < n - 1; right++) {
                    long long first = prefix[left];
                    long long second = prefix[mid] - prefix[left + 1];
                    long long third = prefix[right] - prefix[mid + 1];
                    long long fourth = total - prefix[right + 1];
                    if (first == second && second == third && third == fourth) return true;
                }
            }
        }
        return false;
    }
};
