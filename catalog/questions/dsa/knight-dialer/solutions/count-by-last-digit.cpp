#include <vector>
using namespace std;

class Solution {
public:
    int knightDialer(int n) {
        const long long MOD = 1000000007LL;
        // The digits one jump away from each digit. Every jump also works backwards, so these are the digits it comes from.
        vector<vector<int>> moves = {{4, 6}, {6, 8}, {7, 9}, {4, 8}, {0, 3, 9}, {}, {0, 1, 7}, {2, 6}, {1, 3}, {2, 4}};
        vector<long long> ways(10, 1);  // how many numbers end on each digit: one each at length 1
        for (int jump = 1; jump < n; jump++) {
            vector<long long> after(10, 0);
            for (int digit = 0; digit < 10; digit++) {
                long long arriving = 0;
                for (int source : moves[digit]) {
                    arriving = (arriving + ways[source]) % MOD;
                }
                after[digit] = arriving;
            }
            ways = after;
        }
        long long total = 0;
        for (long long count : ways) total = (total + count) % MOD;
        return (int)total;
    }
};
