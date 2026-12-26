#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findGCD(vector<int>& nums) {
        int a = *min_element(nums.begin(), nums.end());
        int b = *max_element(nums.begin(), nums.end());
        while (b != 0) {
            int left = a % b;
            a = b;
            b = left;
        }
        return a;
    }
};
