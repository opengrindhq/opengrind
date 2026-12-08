#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string isStable(vector<int>& values, vector<int>& parent) {
        int n = values.size();
        vector<vector<int>> children(n);
        int root = -1;
        for (int i = 0; i < n; i++) {
            if (parent[i] == -1) root = i;
            else children[parent[i]].push_back(i);
        }
        vector<int> order;
        vector<int> stack = {root};
        while (!stack.empty()) {
            int u = stack.back();
            stack.pop_back();
            order.push_back(u);
            for (int c : children[u]) stack.push_back(c);
        }
        vector<long long> subSum(values.begin(), values.end());
        vector<long long> subCnt(n, 1);
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            long long dCnt = subCnt[u] - 1;
            long long dSum = subSum[u] - values[u];
            if (dCnt > 0 && (long long)values[u] * dCnt <= dSum) return "UNSTABLE";
            if (parent[u] != -1) {
                subSum[parent[u]] += subSum[u];
                subCnt[parent[u]] += subCnt[u];
            }
        }
        return "STABLE";
    }
};
