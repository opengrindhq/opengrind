#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSharedDigits(vector<int>& nums) {
        vector<int> bestEnding(10, 0);
        int answer = 0;
        for (int x : nums) {
            string digits = to_string(x);
            int length = 1;
            for (char c : digits) {
                length = max(length, 1 + bestEnding[c - '0']);
            }
            for (char c : digits) {
                bestEnding[c - '0'] = max(bestEnding[c - '0'], length);
            }
            answer = max(answer, length);
        }
        return answer;
    }
};
