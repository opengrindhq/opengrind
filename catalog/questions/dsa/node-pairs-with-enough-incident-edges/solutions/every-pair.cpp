#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPairs(int n, vector<vector<int>>& edges, vector<int>& queries) {
        vector<int> degree(n + 1, 0);
        unordered_map<long long, int> shared;
        for (auto& e : edges) {
            degree[e[0]]++;
            degree[e[1]]++;
            long long key = (long long) min(e[0], e[1]) * (n + 1) + max(e[0], e[1]);
            shared[key]++;
        }
        vector<int> answers;
        for (int q : queries) {
            int count = 0;
            for (int a = 1; a <= n; a++) {
                for (int b = a + 1; b <= n; b++) {
                    auto found = shared.find((long long) a * (n + 1) + b);
                    int both = found == shared.end() ? 0 : found->second;
                    int load = degree[a] + degree[b] - both;
                    if (load > q) {
                        count++;
                    }
                }
            }
            answers.push_back(count);
        }
        return answers;
    }
};
