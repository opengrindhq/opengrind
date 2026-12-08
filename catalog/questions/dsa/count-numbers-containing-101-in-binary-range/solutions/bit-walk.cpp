#include <vector>
using namespace std;

class Solution {
public:
    long long countPatternMatches(long long low, long long high) {
        return countUpto(high) - countUpto(low - 1);
    }

private:
    long long countUpto(long long n) {
        const int trans[4][2] = {{0, 1}, {2, 1}, {0, 3}, {3, 3}};
        const int bits = 60;
        vector<vector<long long>> ways(bits + 1, vector<long long>(4, 0));
        ways[0][3] = 1;
        for (int k = 1; k <= bits; k++)
            for (int s = 0; s < 4; s++)
                ways[k][s] = ways[k - 1][trans[s][0]] + ways[k - 1][trans[s][1]];
        long long total = 0;
        int state = 0;
        for (int i = bits - 1; i >= 0; i--) {
            if ((n >> i) & 1) {
                total += ways[i][trans[state][0]];
                state = trans[state][1];
            } else {
                state = trans[state][0];
            }
        }
        if (state == 3) total++;
        return total;
    }
};
