#include <string>
using namespace std;

class Solution {
public:
    int furthestDistanceFromOrigin(string moves) {
        int left = 0, right = 0, wildcards = 0;
        for (char c : moves) {
            if (c == 'L') left++;
            else if (c == 'R') right++;
            else wildcards++;
        }
        int gap = left - right;
        if (gap < 0) gap = -gap;
        return gap + wildcards;
    }
};
