#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string triangleType(vector<int>& nums) {
        int a = nums[0], b = nums[1], c = nums[2];
        int total = a + b + c;
        for (int side : nums) {
            int others = total - side;
            // Each side must be shorter than the other two together. A flat line does not count.
            if (others <= side) return "none";
        }
        // One different length, then two, then three.
        if (a == b && b == c) return "equilateral";
        if (a == b || b == c || a == c) return "isosceles";
        return "scalene";
    }
};
