#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> connectedQueries(vector<int>& positions, int threshold, vector<vector<int>>& queries) {
        int n = positions.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return positions[a] < positions[b]; });
        vector<int> group(n, 0);
        for (int k = 1; k < n; k++) {
            int gap = positions[order[k]] - positions[order[k - 1]];
            group[order[k]] = group[order[k - 1]] + (gap > threshold ? 1 : 0);
        }
        vector<bool> answer;
        for (auto& q : queries) answer.push_back(group[q[0]] == group[q[1]]);
        return answer;
    }
};
