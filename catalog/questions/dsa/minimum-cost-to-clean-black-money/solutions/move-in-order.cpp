#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& houses) {
        vector<int> left(houses);  // below zero: money still to move, above zero: room still free
        long long total = 0;
        int white = 0;
        for (int black = 0; black < (int)left.size(); black++) {
            while (left[black] < 0) {
                while (left[white] <= 0) white++;
                int units = min(-left[black], left[white]);
                int distance = abs(white - black);
                long long cost = (long long)units * distance;
                left[black] += units;
                left[white] -= units;
                total += cost;
            }
        }
        return total;
    }
};
