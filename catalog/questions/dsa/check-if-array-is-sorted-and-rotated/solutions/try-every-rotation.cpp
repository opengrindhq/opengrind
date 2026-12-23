#include <vector>
using namespace std;

class Solution {
public:
    bool check(vector<int>& nums) {
        int n = (int)nums.size();
        for (int shift = 0; shift < n; shift++) {
            vector<int> rotated(nums.begin() + shift, nums.end());
            rotated.insert(rotated.end(), nums.begin(), nums.begin() + shift);
            bool inOrder = true;
            for (int i = 0; i < n - 1; i++) {
                int value = rotated[i];
                int after = rotated[i + 1];
                if (value > after) {
                    inOrder = false;
                    break;
                }
            }
            if (inOrder) {
                return true;
            }
        }
        return false;
    }
};
