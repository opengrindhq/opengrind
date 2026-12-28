#include <vector>
using namespace std;

class Solution {
public:
    int smallestUnreachableOr(vector<int>& nums) {
        for (int target = 1; ; target++) {
            vector<int> fits;
            for (int v : nums) {
                if ((v | target) == target) fits.push_back(v);
            }
            int made = 0;
            for (int v : fits) made |= v;
            if (made != target) return target;
        }
    }
};
