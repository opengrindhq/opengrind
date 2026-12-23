#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeArray(vector<int>& nums) {
        vector<int> result = nums;
        for (int slot = 0; slot < (int)result.size(); slot++) {
            bool wantPositive = slot % 2 == 0;
            // Find the first value at or after this slot with the wanted sign, and move it into the slot.
            int j = slot;
            while ((result[j] > 0) != wantPositive) j++;
            int value = result[j];
            result.erase(result.begin() + j);
            result.insert(result.begin() + slot, value);
        }
        return result;
    }
};
