#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string findDifferentBinaryString(vector<string>& nums) {
        string answer;
        for (size_t i = 0; i < nums.size(); i++) {
            // Bit i is the opposite of bit i of nums[i], so the answer differs from every string in nums.
            answer += nums[i][i] == '0' ? '1' : '0';
        }
        return answer;
    }
};
