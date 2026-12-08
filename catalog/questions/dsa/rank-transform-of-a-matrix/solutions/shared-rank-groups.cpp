#include <algorithm>
#include <map>
#include <numeric>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> matrixRankTransform(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        vector<tuple<int, int, int>> cells;
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                cells.emplace_back(matrix[r][c], r, c);
        sort(cells.begin(), cells.end());

        // Nodes 0..m-1 are rows, m..m+n-1 are columns.
        vector<int> parent(m + n), lastRank(m + n, 0);
        iota(parent.begin(), parent.end(), 0);
        auto rootOf = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };

        vector<vector<int>> answer(m, vector<int>(n, 0));
        size_t start = 0;
        while (start < cells.size()) {
            size_t end = start;
            while (end < cells.size() && get<0>(cells[end]) == get<0>(cells[start])) end++;
            for (size_t k = start; k < end; k++) {
                int r = get<1>(cells[k]), c = m + get<2>(cells[k]);
                parent[rootOf(r)] = rootOf(c);
            }
            map<int, int> best;
            for (size_t k = start; k < end; k++) {
                int r = get<1>(cells[k]), c = m + get<2>(cells[k]);
                int root = rootOf(r);
                best[root] = max(best[root], max(lastRank[r], lastRank[c]));
            }
            for (size_t k = start; k < end; k++) {
                int r = get<1>(cells[k]), c = get<2>(cells[k]);
                int value = best[rootOf(r)] + 1;
                answer[r][c] = value;
                lastRank[r] = value;
                lastRank[m + c] = value;
            }
            for (size_t k = start; k < end; k++) {
                parent[get<1>(cells[k])] = get<1>(cells[k]);
                parent[m + get<2>(cells[k])] = m + get<2>(cells[k]);
            }
            start = end;
        }
        return answer;
    }
};
