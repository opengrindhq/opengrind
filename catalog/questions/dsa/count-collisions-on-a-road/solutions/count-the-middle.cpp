#include <string>
using namespace std;

class Solution {
public:
    int countCollisions(string directions) {
        // Leading L cars and trailing R cars leave the road without meeting anything, so trim them.
        int left = 0, right = (int)directions.size();
        while (left < right && directions[left] == 'L') left++;
        while (right > left && directions[right - 1] == 'R') right--;
        // Every moving car left in the middle takes part in exactly one collision.
        int count = 0;
        for (int i = left; i < right; i++)
            if (directions[i] != 'S') count++;
        return count;
    }
};
