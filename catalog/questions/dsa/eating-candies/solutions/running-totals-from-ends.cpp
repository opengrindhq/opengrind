#include <vector>
using namespace std;

class Solution {
public:
    vector<int> eatCandies(vector<int>& sizes) {
        int leftTotal = sizes[0], rightTotal = 0;
        int moves = 1;
        int last = sizes[0];  // what the previous move took
        int lo = 1, hi = (int)sizes.size() - 1;  // the candies still in the row
        bool leftTurn = false;
        while (lo <= hi) {
            int taken = 0;
            while (lo <= hi && taken <= last) {
                int candy;
                if (leftTurn) {
                    candy = sizes[lo];
                    lo++;
                } else {
                    candy = sizes[hi];
                    hi--;
                }
                taken += candy;
            }
            if (leftTurn) {
                leftTotal += taken;
            } else {
                rightTotal += taken;
            }
            moves++;
            last = taken;
            leftTurn = !leftTurn;
        }
        return {moves, leftTotal, rightTotal};
    }
};
