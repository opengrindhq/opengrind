#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        // Rewrites the array for real each time a zero is met, then keeps scanning.
        vector<int> values = nums;
        int ops = 0;
        int n = values.size();
        for (int i = 0; i < n; i++) {
            if (values[i] == 0) {
                ops++;
                for (int j = i; j < n; j++) {
                    values[j] ^= 1;
                }
            }
        }
        return ops;
    }
};
