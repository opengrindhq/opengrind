#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumLength(vector<int>& nums) {
        int n = nums.size();
        vector<int> parity(n);
        for (int i = 0; i < n; i++) {
            parity[i] = nums[i] % 2;
        }
        // The longest good list ending at nums[i], with every pair sum even and with every pair sum odd.
        // A number alone is a list of 1.
        vector<int> even(n, 1);
        vector<int> odd(n, 1);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                if (parity[j] == parity[i]) {
                    even[i] = max(even[i], even[j] + 1);
                } else {
                    odd[i] = max(odd[i], odd[j] + 1);
                }
            }
        }
        return max(*max_element(even.begin(), even.end()), *max_element(odd.begin(), odd.end()));
    }
};
