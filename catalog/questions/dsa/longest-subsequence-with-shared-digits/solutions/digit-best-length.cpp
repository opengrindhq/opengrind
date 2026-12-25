#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSharedDigits(vector<int>& nums) {
        // bestEnding[d]: the longest chain so far that ends in a number containing the digit d.
        vector<int> bestEnding(10, 0);
        int answer = 0;
        for (int x : nums) {
            string digits = to_string(x);
            // Read every slot of x before writing any, so x never follows itself.
            int before = 0;
            for (char c : digits) {
                before = max(before, bestEnding[c - '0']);
            }
            int length = before + 1;
            for (char c : digits) {
                bestEnding[c - '0'] = max(bestEnding[c - '0'], length);
            }
            answer = max(answer, length);
        }
        return answer;
    }
};
