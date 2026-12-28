#include <string>
using namespace std;

class Solution {
public:
    bool sumGame(string num) {
        int half = num.size() / 2;
        long long leftSum = 0, rightSum = 0;
        int leftMarks = 0, rightMarks = 0;
        for (int i = 0; i < (int)num.size(); i++) {
            char c = num[i];
            if (i < half) {
                if (c == '?') {
                    leftMarks++;
                } else {
                    leftSum += c - '0';
                }
            } else {
                if (c == '?') {
                    rightMarks++;
                } else {
                    rightSum += c - '0';
                }
            }
        }
        if ((leftMarks + rightMarks) % 2 == 1) {
            return true;
        }
        long long sumSide = 2 * (leftSum - rightSum);
        long long markSide = 9LL * (rightMarks - leftMarks);
        return sumSide != markSide;
    }
};
