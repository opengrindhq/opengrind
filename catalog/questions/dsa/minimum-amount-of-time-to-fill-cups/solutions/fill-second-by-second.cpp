#include <vector>
using namespace std;

class Solution {
public:
    int fillCups(vector<int>& amount) {
        vector<int> left = amount;
        int cupsLeft = left[0] + left[1] + left[2];
        int seconds = 0;
        while (cupsLeft > 0) {
            // The kind with the most cups left.
            int top = 0;
            for (int kind = 1; kind < 3; kind++) {
                if (left[kind] > left[top]) top = kind;
            }
            // The kind with the most cups left among the other two.
            int other = top == 0 ? 1 : 0;
            for (int kind = 0; kind < 3; kind++) {
                if (kind != top && left[kind] > left[other]) other = kind;
            }
            left[top]--;
            cupsLeft--;
            if (left[other] > 0) {
                left[other]--;
                cupsLeft--;
            }
            seconds++;
        }
        return seconds;
    }
};
