#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxGoodNumber(vector<int>& nums) {
        vector<int> order = {0, 1, 2};
        int best = 0;
        do {
            string joined;
            for (int idx : order) {
                string bits;
                int x = nums[idx];
                do {
                    bits.insert(bits.begin(), char('0' + (x & 1)));
                    x >>= 1;
                } while (x > 0);
                joined += bits;
            }
            best = max(best, stoi(joined, nullptr, 2));
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
