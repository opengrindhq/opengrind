#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortMatrix(vector<vector<int>>& mat) {
        int n = mat.size();
        // The front of a row is its first value not taken yet. Only the fronts are kept.
        using Front = tuple<int, int, int>;
        priority_queue<Front, vector<Front>, greater<Front>> heap;
        for (int r = 0; r < n; r++) {
            heap.push(Front(mat[r][0], r, 0));
        }
        vector<int> result;
        result.reserve((size_t)n * n);
        while (!heap.empty()) {
            Front top = heap.top();
            heap.pop();
            int value = get<0>(top), r = get<1>(top), c = get<2>(top);
            result.push_back(value);
            if (c + 1 < n) {
                int following = mat[r][c + 1];
                heap.push(Front(following, r, c + 1));
            }
        }
        return result;
    }
};
