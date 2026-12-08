#include <algorithm>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumValueSum(vector<vector<int>>& board) {
        int m = board.size(), n = board[0].size();
        vector<tuple<long long, int, int>> cands;
        for (int r = 0; r < m; r++) {
            vector<int> cols(n);
            for (int c = 0; c < n; c++) cols[c] = c;
            partial_sort(cols.begin(), cols.begin() + 3, cols.end(),
                         [&](int a, int b) { return board[r][a] > board[r][b]; });
            for (int k = 0; k < 3; k++) cands.emplace_back((long long)board[r][cols[k]], r, cols[k]);
        }
        sort(cands.rbegin(), cands.rend());
        int L = cands.size();
        long long best = 0;
        bool found = false;
        for (int i = 0; i < L; i++) {
            long long vi = get<0>(cands[i]);
            int ri = get<1>(cands[i]), ci = get<2>(cands[i]);
            if (found && 3 * vi <= best) break;
            for (int j = i + 1; j < L; j++) {
                long long vj = get<0>(cands[j]);
                int rj = get<1>(cands[j]), cj = get<2>(cands[j]);
                if (found && vi + 2 * vj <= best) break;
                if (rj == ri || cj == ci) continue;
                for (int k = j + 1; k < L; k++) {
                    long long vk = get<0>(cands[k]);
                    int rk = get<1>(cands[k]), ck = get<2>(cands[k]);
                    if (rk == ri || rk == rj || ck == ci || ck == cj) continue;
                    long long total = vi + vj + vk;
                    if (!found || total > best) {
                        best = total;
                        found = true;
                    }
                    break;
                }
            }
        }
        return best;
    }
};
