#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minTimeToType(string word) {
        int total = 0;
        int pos = 0;
        for (char ch : word) {
            int target = ch - 'a';
            // Count one step at a time, each way round. A full turn is 26 steps.
            int clockwise = 0;
            while (clockwise < 26 && (pos + clockwise) % 26 != target) {
                clockwise++;
            }
            int counter = 0;
            while (counter < 26 && (pos - counter + 26) % 26 != target) {
                counter++;
            }
            int moves = min(clockwise, counter);
            total += moves + 1;
            pos = target;
        }
        return total;
    }
};
