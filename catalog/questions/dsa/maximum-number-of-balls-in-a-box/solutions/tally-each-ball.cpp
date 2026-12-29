#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countBalls(int lowLimit, int highLimit) {
        int highestBox = 9 * to_string(highLimit).size();
        vector<int> boxes(highestBox + 1, 0);
        int best = 0;
        for (int ball = lowLimit; ball <= highLimit; ball++) {
            int total = 0;
            for (int number = ball; number > 0; number /= 10) {
                total += number % 10;
            }
            boxes[total]++;
            best = max(best, boxes[total]);
        }
        return best;
    }
};
