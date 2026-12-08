#include <string>
using namespace std;

class Solution {
public:
    int minFlips(string target) {
        int flips = 0;
        char previous = '0';  // s starts as all zeros
        for (char bit : target) {
            if (bit != previous) {
                flips++;
                previous = bit;
            }
        }
        return flips;
    }
};
