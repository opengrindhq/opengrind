#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPairs(int n, vector<vector<int>>& edges, vector<int>& queries) {
        vector<int> degree(n + 1, 0);
        map<pair<int, int>, int> shared;
        for (auto& e : edges) {
            degree[e[0]]++;
            degree[e[1]]++;
            shared[make_pair(min(e[0], e[1]), max(e[0], e[1]))]++;
        }
        vector<int> answers;
        for (int q : queries) {
            int count = 0;
            for (int a = 1; a <= n; a++) {
                for (int b = a + 1; b <= n; b++) {
                    auto found = shared.find(make_pair(a, b));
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
