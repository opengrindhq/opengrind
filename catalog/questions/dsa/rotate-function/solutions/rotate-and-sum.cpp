#include <vector>
using namespace std;

class Solution {
public:
    long long maxRotateFunction(vector<int>& nums) {
        int n = (int)nums.size();
        long long best = 0;
        for (int k = 0; k < n; k++) {
            // Rotating by k brings the last k elements to the front.
            vector<int> rotated(nums.end() - k, nums.end());
            rotated.insert(rotated.end(), nums.begin(), nums.end() - k);
            long long value = 0;
            for (int i = 0; i < n; i++) value += (long long)i * rotated[i];
            if (k == 0 || value > best) best = value;
        }
        return best;
    }
};
