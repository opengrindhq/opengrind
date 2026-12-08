#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums) {
        int ones = 0, twos = 0, threes = 0;  // the longest kept run that ends in a 1, a 2 and a 3
        for (int x : nums) {
            if (x == 1) {
                ones += 1;
            } else if (x == 2) {
                twos = max(ones, twos) + 1;
            } else {
                threes = max({ones, twos, threes}) + 1;
            }
        }
        return (int)nums.size() - max({ones, twos, threes});
    }
};
