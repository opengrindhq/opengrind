#include <vector>
using namespace std;

class Solution {
public:
    double getProbability(vector<int>& balls) {
        int k = balls.size();
        int total = 0;
        for (int count : balls) total += count;
        int n = total / 2;

        vector<vector<long long>> binom(total + 1, vector<long long>(total + 1, 0));
        for (int a = 0; a <= total; a++) {
            binom[a][0] = 1;
            for (int b = 1; b <= a; b++) binom[a][b] = binom[a - 1][b - 1] + binom[a - 1][b];
        }

        // ways[taken][d1][d2]: ways to put `taken` balls in box one so far, with d1 colors in box one and d2 in box two.
        vector<vector<vector<long long>>> ways(n + 1, vector<vector<long long>>(k + 1, vector<long long>(k + 1, 0)));
        ways[0][0][0] = 1;
        for (int color = 0; color < k; color++) {
            int count = balls[color];
            vector<vector<vector<long long>>> nxt(n + 1, vector<vector<long long>>(k + 1, vector<long long>(k + 1, 0)));
            for (int taken = 0; taken <= n; taken++) {
                for (int d1 = 0; d1 <= k; d1++) {
                    for (int d2 = 0; d2 <= k; d2++) {
                        long long w = ways[taken][d1][d2];
                        if (w == 0) continue;
                        for (int c = 0; c <= count && taken + c <= n; c++) {
                            long long picks = binom[count][c];
                            long long added = w * picks;
                            int nd1 = d1 + (c > 0 ? 1 : 0);
                            int nd2 = d2 + (count - c > 0 ? 1 : 0);
                            nxt[taken + c][nd1][nd2] += added;
                        }
                    }
                }
            }
            ways = nxt;
        }

        long long same = 0;
        for (int d = 0; d <= k; d++) same += ways[n][d][d];
        return (double)same / (double)binom[total][n];
    }
};
