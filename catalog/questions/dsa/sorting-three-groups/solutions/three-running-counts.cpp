#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums) {
        int ones = 0, twos = 0, threes = 0;  // the longest kept list that ends in a 1, a 2 and a 3
        for (int x : nums) {
            if (x == 1) {
                int before = ones;  // the longest list this number may follow
                ones = before + 1;
            } else if (x == 2) {
                int before = max(ones, twos);
                twos = before + 1;
            } else {
                int before = max({ones, twos, threes});
                threes = before + 1;
            }
        }
        return (int)nums.size() - max({ones, twos, threes});
    }
};
