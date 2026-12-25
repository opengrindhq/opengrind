#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string findDifferentBinaryString(vector<string>& nums) {
        string answer;
        for (size_t i = 0; i < nums.size(); i++) {
            char bit = nums[i][i];
            // The opposite bit makes the answer differ from nums[i] at position i.
            char opposite = bit == '0' ? '1' : '0';
            answer += opposite;
        }
        return answer;
    }
};
