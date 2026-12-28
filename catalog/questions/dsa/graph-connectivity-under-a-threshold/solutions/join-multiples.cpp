#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> areConnected(int n, int threshold, vector<vector<int>>& queries) {
        // parent[x] == x marks a root, the city that stands for its group.
        vector<int> parent(n + 1);
        iota(parent.begin(), parent.end(), 0);
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };

        // Join each usable divisor z to its multiples: 2z, 3z, and so on up to n.
        for (int z = threshold + 1; z <= n; z++) {
            for (int m = 2 * z; m <= n; m += z) {
                int rootM = find(m), rootZ = find(z);
                parent[rootM] = rootZ;
            }
        }

        vector<bool> answer;
        for (auto& query : queries) {
            int rootA = find(query[0]), rootB = find(query[1]);
            answer.push_back(rootA == rootB);
        }
        return answer;
    }
};
