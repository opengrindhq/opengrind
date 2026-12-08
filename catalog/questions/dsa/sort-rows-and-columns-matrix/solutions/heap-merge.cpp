#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortMatrix(vector<vector<int>>& mat) {
        int n = mat.size();
        typedef tuple<int, int, int> Item;
        priority_queue<Item, vector<Item>, greater<Item>> pq;
        for (int r = 0; r < n; r++) pq.push(Item(mat[r][0], r, 0));
        vector<int> result;
        result.reserve((size_t)n * n);
        while (!pq.empty()) {
            Item top = pq.top();
            pq.pop();
            int value = get<0>(top), r = get<1>(top), c = get<2>(top);
            result.push_back(value);
            if (c + 1 < n) pq.push(Item(mat[r][c + 1], r, c + 1));
        }
        return result;
    }
};
