#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int leastHammingDistance(vector<int>& source, vector<int>& target, vector<vector<int>>& allowedSwaps) {
        int n = source.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        for (auto& swap : allowedSwaps) parent[root(swap[0])] = root(swap[1]);

        unordered_map<long long, int> available;
        for (int i = 0; i < n; i++) available[(long long)root(i) * 200001 + source[i]]++;
        int matched = 0;
        for (int i = 0; i < n; i++) {
            auto it = available.find((long long)root(i) * 200001 + target[i]);
            if (it != available.end() && it->second > 0) {
                it->second--;
                matched++;
            }
        }
        return n - matched;
    }
};
