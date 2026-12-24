#include <vector>

using namespace std;

class Solution {
public:
    int minKBitFlips(vector<int>& nums, int k) {
        vector<int> arr(nums);
        int n = arr.size();
        int ans = 0;
        for (int i = 0; i < n; i++) {
            if (arr[i] == 0) {
                if (i + k > n) {
                    return -1;
                }
                for (int j = i; j < i + k; j++) {
                    arr[j] ^= 1;
                }
                ans++;
            }
        }
        return ans;
    }
};
