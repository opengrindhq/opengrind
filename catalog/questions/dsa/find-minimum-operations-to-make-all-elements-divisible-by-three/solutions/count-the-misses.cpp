#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums) {
        int count = 0;
        for (int x : nums) {
            int remainder = x % 3;
            if (remainder != 0) {
                count++;
            }
        }
        return count;
    }
};
