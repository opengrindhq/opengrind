#include <algorithm>
#include <climits>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int minArraySum(vector<int>& nums, int k, int op1, int op2) {
        const int INF = INT_MAX;
        // best[a][b]: the smallest sum so far after a halvings and b subtractions have been used.
        vector<vector<int>> best(op1 + 1, vector<int>(op2 + 1, INF));
        best[0][0] = 0;
        for (int idx = 0; idx < (int)nums.size(); idx++) {
            int x = nums[idx];
            int half = (x + 1) / 2;
            // Each option: (halvings used, subtractions used, the value left at this position).
            vector<tuple<int, int, int>> options = {{0, 0, x}, {1, 0, half}};
            vector<int> both;
            if (x >= k) {
                int lower = x - k;
                options.push_back({0, 1, lower});
                both.push_back((lower + 1) / 2);
            }
            if (half >= k) both.push_back(half - k);
            if (!both.empty()) options.push_back({1, 1, *min_element(both.begin(), both.end())});

            vector<vector<int>> nextBest(op1 + 1, vector<int>(op2 + 1, INF));
            // After idx values, at most idx halvings and idx subtractions have been used.
            for (int a = 0; a <= min(op1, idx); a++) {
                for (int b = 0; b <= min(op2, idx); b++) {
                    int cur = best[a][b];
                    if (cur == INF) continue;
                    for (auto [halvings, subtractions, value] : options) {
                        int na = a + halvings, nb = b + subtractions;
                        if (na <= op1 && nb <= op2) {
                            int total = cur + value;
                            nextBest[na][nb] = min(nextBest[na][nb], total);
                        }
                    }
                }
            }
            best = nextBest;
        }
        int answer = INF;
        for (auto& row : best) for (int v : row) answer = min(answer, v);
        return answer;
    }
};
