#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(vector<int>& nums) {
        int best = 0, second = 0;
        for (int x : nums) {
            if (x > best) {
                second = best;
                best = x;
            } else if (x > second) {
                second = x;
            }
        }
        int product = (best - 1) * (second - 1);
        return product;
    }
};
