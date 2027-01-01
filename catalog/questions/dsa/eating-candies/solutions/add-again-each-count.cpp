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
            int count = 0;
            int taken = 0;
            while (taken <= last && count < hi - lo + 1) {
                count++;
                taken = 0;  // add this many candies from zero
                for (int k = 0; k < count; k++) {
                    int i = leftTurn ? lo + k : hi - k;
                    taken += sizes[i];
                }
            }
            if (leftTurn) {
                leftTotal += taken;
                lo += count;
            } else {
                rightTotal += taken;
                hi -= count;
            }
            moves++;
            last = taken;
            leftTurn = !leftTurn;
        }
        return {moves, leftTotal, rightTotal};
    }
};
