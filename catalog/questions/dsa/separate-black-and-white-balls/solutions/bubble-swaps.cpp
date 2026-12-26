#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    long long minimumSteps(string s) {
        string balls = s;
        long long steps = 0;
        bool swapped = true;
        while (swapped) {
            swapped = false;
            for (int i = 0; i + 1 < (int)balls.size(); i++) {
                if (balls[i] == '1' && balls[i + 1] == '0') {
                    swap(balls[i], balls[i + 1]);
                    steps++;
                    swapped = true;
                }
            }
        }
        return steps;
    }
};
