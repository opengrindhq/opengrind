#include <vector>
using namespace std;

class Solution {
public:
    int knightDialer(int n) {
        const long long MOD = 1000000007LL;
        // The digits the knight can jump to from each digit.
        vector<vector<int>> moves = {{4, 6}, {6, 8}, {7, 9}, {4, 8}, {0, 3, 9}, {}, {0, 1, 7}, {2, 6}, {1, 3}, {2, 4}};
        vector<long long> ways(10, 1);
        for (int step = 1; step < n; step++) {
            vector<long long> next(10, 0);
            for (int digit = 0; digit < 10; digit++) {
                for (int from : moves[digit]) {
                    next[digit] = (next[digit] + ways[from]) % MOD;
                }
            }
            ways = next;
        }
        long long total = 0;
        for (long long w : ways) total = (total + w) % MOD;
        return (int)total;
    }
};
