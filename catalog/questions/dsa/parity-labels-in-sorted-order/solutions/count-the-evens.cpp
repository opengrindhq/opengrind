#include <vector>
using namespace std;

class Solution {
public:
    vector<int> parityLabelsSorted(vector<int>& nums) {
        int zeros = 0;
        for (int x : nums) {
            if (x % 2 == 0) zeros++;
        }
        vector<int> out(zeros, 0);
        out.resize(nums.size(), 1);
        return out;
    }
};
