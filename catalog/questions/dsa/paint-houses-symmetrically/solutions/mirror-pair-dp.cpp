#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(int n, vector<vector<int>>& cost) {
        // State a * 3 + b: colour a on the left house of the pair, colour b on the right house, a != b.
        const long long INF = 1LL << 60;
        vector<long long> best(9, INF);
        for (int a = 0; a < 3; a++)
            for (int b = 0; b < 3; b++)
                if (a != b) best[a * 3 + b] = cost[0][a] + cost[n - 1][b];
        for (int i = 1; i < n / 2; i++) {
            int j = n - 1 - i;
            vector<long long> next(9, INF);
            for (int a = 0; a < 3; a++)
                for (int b = 0; b < 3; b++) {
                    if (a == b) continue;
                    long long cheapest = INF;
                    for (int pa = 0; pa < 3; pa++)
                        for (int pb = 0; pb < 3; pb++)
                            if (pa != pb && pa != a && pb != b) cheapest = min(cheapest, best[pa * 3 + pb]);
                    next[a * 3 + b] = cheapest + cost[i][a] + cost[j][b];
                }
            best = next;
        }
        long long answer = INF;
        for (int a = 0; a < 3; a++)
            for (int b = 0; b < 3; b++)
                if (a != b) answer = min(answer, best[a * 3 + b]);
        return answer;
    }
};
