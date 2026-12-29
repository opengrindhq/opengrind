#include <numeric>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getCoprimes(vector<int>& nums, vector<vector<int>>& edges) {
        int n = nums.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> parent(n, -1);
        vector<bool> seen(n, false);
        seen[0] = true;
        queue<int> queue;
        queue.push(0);
        while (!queue.empty()) {
            int v = queue.front();
            queue.pop();
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    queue.push(w);
                }
            }
        }

        vector<int> answer(n, -1);
        for (int i = 0; i < n; i++) {
            int p = parent[i];
            while (p != -1) {
                int shared = gcd(nums[i], nums[p]);
                if (shared == 1) {
                    answer[i] = p;
                    break;
                }
                p = parent[p];
            }
        }
        return answer;
    }
};
