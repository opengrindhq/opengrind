#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minSteps(int n) {
        if (n == 1) return 0;
        // move names the choice being tried, so a trace of the calls can be read.
        string move = "−1";
        int rest = minSteps(n - 1);
        if (n % 2 == 0) {
            move = "÷2";
            rest = min(rest, minSteps(n / 2));
        }
        if (n % 3 == 0) {
            move = "÷3";
            rest = min(rest, minSteps(n / 3));
        }
        int fewest = rest + 1;
        return fewest;
    }
};
