#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int furthestDistanceFromOrigin(string moves) {
        int left = 0, right = 0, wildcards = 0;
        for (char move : moves) {
            if (move == 'L') left++;
            else if (move == 'R') right++;
            else wildcards++;
        }
        int gap = abs(left - right);  // how far from 0 the fixed steps alone finish
        int furthest = gap + wildcards;
        return furthest;
    }
};
