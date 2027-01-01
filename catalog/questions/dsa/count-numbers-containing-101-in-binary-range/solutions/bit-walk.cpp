#include <vector>
using namespace std;

class Solution {
public:
    long long countPatternMatches(long long low, long long high) {
        int bits = 1;
        while ((high >> bits) > 0) bits++;
        vector<vector<long long>> ways = countWays(bits);
        long long upToHigh = countUpto(high, ways);
        long long belowLow = countUpto(low - 1, ways);
        return upToHigh - belowLow;
    }

private:
    // States: 0 nothing useful yet, 1 ends in 1, 2 ends in 10, 3 found 101.
    // moves[state][bit] is the state after adding that bit.
    const int moves[4][2] = {{0, 1}, {2, 1}, {0, 3}, {3, 3}};

    // ways[k][s]: how many strings of k more bits take state s to found.
    vector<vector<long long>> countWays(int bits) {
        vector<vector<long long>> ways(bits, vector<long long>(4, 0));
        ways[0][3] = 1;
        for (int k = 1; k < bits; k++)
            for (int s = 0; s < 4; s++)
                ways[k][s] = ways[k - 1][moves[s][0]] + ways[k - 1][moves[s][1]];
        return ways;
    }

    long long countUpto(long long n, const vector<vector<long long>>& ways) {
        long long total = 0;
        int state = 0;
        for (int i = (int)ways.size() - 1; i >= 0; i--) {
            int bit = (n >> i) & 1;
            if (bit == 1) {
                // A 0 here makes a smaller number, so the i bits after it are free.
                int branch = moves[state][0];
                long long added = ways[i][branch];
                total += added;
            }
            state = moves[state][bit];
        }
        if (state == 3) total++;  // n itself
        return total;
    }
};
