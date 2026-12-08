#include <vector>
using namespace std;

class Solution {
public:
    int minElement(vector<int>& nums) {
        int best = -1;
        for (int n : nums) {
            int total = 0;
            for (; n > 0; n /= 10) total += n % 10;
            if (best < 0 || total < best) best = total;
        }
        return best;
    }
};
