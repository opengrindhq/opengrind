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
        vector<int> group(n, -1);
        int current = 0;
        group[order[0]] = current;
        for (int k = 1; k < n; k++) {
            int node = order[k];
            int left = positions[order[k - 1]];
            int right = positions[node];
            int gap = right - left;
            if (gap > threshold) current++;
            group[node] = current;
        }
        vector<bool> answer;
        for (auto& query : queries) {
            int a = query[0], b = query[1];
            answer.push_back(group[a] == group[b]);
        }
        return answer;
    }
};
