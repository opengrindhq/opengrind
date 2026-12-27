#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    bool aliceWins(vector<int>& stones) {
        int counts[3] = {0, 0, 0};
        for (int value : stones) {
            int kind = value % 3;
            counts[kind]++;
        }
        int zeros = counts[0], ones = counts[1], twos = counts[2];
        if (zeros % 2 == 0) return ones >= 1 && twos >= 1;
        return abs(ones - twos) > 2;
    }
};
