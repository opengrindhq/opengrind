#include <vector>
using namespace std;

class Solution {
public:
    bool hasTrailingZeros(vector<int>& nums) {
        int evens = 0;
        for (int x : nums) {
            if (x % 2 == 0) evens++;
        }
        return evens >= 2;
    }
};
