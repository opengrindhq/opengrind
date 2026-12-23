#include <vector>
using namespace std;

class Solution {
public:
    int countLongestIncreasing(vector<int>& nums) {
        int n = (int)nums.size();
        int best = 0, count = 0;
        // Whether each number is picked, counted up like a binary number. No machine word has enough bits for a long list.
        vector<bool> mask(n, false);
        while (true) {
            int bit = 0;
            while (bit < n && mask[bit]) mask[bit++] = false;
            if (bit == n) break;  // every choice has been tried
            mask[bit] = true;
            vector<int> picked;
            for (int i = 0; i < n; i++) {
                if (mask[i]) picked.push_back(nums[i]);
            }
            bool rising = true;
            for (size_t i = 0; i + 1 < picked.size(); i++) {
                if (picked[i] >= picked[i + 1]) rising = false;
            }
            if (!rising) continue;
            if ((int)picked.size() > best) {
                best = (int)picked.size();
                count = 1;
            } else if ((int)picked.size() == best) {
                count++;
            }
        }
        return count;
    }
};
