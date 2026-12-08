#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string triangleType(vector<int>& nums) {
        int a = nums[0], b = nums[1], c = nums[2];
        // Each side must be shorter than the other two together; a flat line does not count.
        if (a + b <= c || b + c <= a || a + c <= b) return "none";
        if (a == b && b == c) return "equilateral";
        if (a == b || b == c || a == c) return "isosceles";
        return "scalene";
    }
};
