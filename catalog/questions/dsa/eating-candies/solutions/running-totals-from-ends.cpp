#include <vector>
using namespace std;

class Solution {
public:
    vector<int> eatCandies(vector<int>& sizes) {
        int n = sizes.size();
        int leftTotal = sizes[0];
        int rightTotal = 0;
        int moves = 1;
        int lo = 1, hi = n - 1;
        int prev = leftTotal;
        bool leftTurn = false;
        while (lo <= hi) {
            int s = 0;
            if (leftTurn) {
                while (lo <= hi && s <= prev) { s += sizes[lo]; lo++; }
                leftTotal += s;
            } else {
                while (lo <= hi && s <= prev) { s += sizes[hi]; hi--; }
                rightTotal += s;
            }
            moves++;
            prev = s;
            leftTurn = !leftTurn;
        }
        return {moves, leftTotal, rightTotal};
    }
};
