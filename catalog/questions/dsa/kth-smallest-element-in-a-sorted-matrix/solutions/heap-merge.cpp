#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int kthSmallest(vector<vector<int>>& matrix, int k) {
        int n = matrix.size();
        // The front of a row is its first cell not taken yet. Only the fronts are kept.
        using Front = tuple<int, int, int>;
        priority_queue<Front, vector<Front>, greater<Front>> heap;
        for (int r = 0; r < n; ++r) {
            heap.emplace(matrix[r][0], r, 0);
        }
        int value = 0;
        for (int taken = 0; taken < k; ++taken) {
            Front top = heap.top();
            heap.pop();
            value = get<0>(top);
            int r = get<1>(top), c = get<2>(top);
            if (c + 1 < n) {
                int following = matrix[r][c + 1];
                heap.emplace(following, r, c + 1);
            }
        }
        return value;
    }
};
