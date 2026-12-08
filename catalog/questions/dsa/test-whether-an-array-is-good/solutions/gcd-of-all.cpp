#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    bool isGoodArray(vector<int>& nums) {
        int common = 0;
        for (int x : nums) {
            common = std::gcd(common, x);
        }
        return common == 1;
    }
};
