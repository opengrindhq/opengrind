#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> areConnected(int n, int threshold, vector<vector<int>>& queries) {
        vector<int> parent(n + 1);
        iota(parent.begin(), parent.end(), 0);
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        for (int z = threshold + 1; z <= n; z++) {
            for (int m = 2 * z; m <= n; m += z) {
                parent[root(m)] = root(z);
            }
        }
        vector<bool> answer;
        for (auto& q : queries) {
            answer.push_back(root(q[0]) == root(q[1]));
        }
        return answer;
    }
};
