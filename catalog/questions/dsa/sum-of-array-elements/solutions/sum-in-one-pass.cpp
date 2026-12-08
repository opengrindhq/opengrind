#include <vector>
using namespace std;

class Solution {
public:
    int arraySum(vector<int>& nums) {
        int total = 0;
        for (int x : nums) {
            total += x;
        }
        return total;
    }
};
