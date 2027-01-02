#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int leastHammingDistance(vector<int>& source, vector<int>& target, vector<vector<int>>& allowedSwaps) {
        int n = source.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        for (auto& pair : allowedSwaps) {
            int ra = find(pair[0]), rb = find(pair[1]);
            parent[ra] = rb;
        }
        vector<int> group(n);
        for (int i = 0; i < n; i++) group[i] = find(i);

        // How many copies of each value the source offers inside each group.
        // One number holds the group and the value: values stay below 200001.
        unordered_map<long long, int> available;
        for (int i = 0; i < n; i++) available[(long long)group[i] * 200001 + source[i]]++;

        int matched = 0;
        for (int i = 0; i < n; i++) {
            auto it = available.find((long long)group[i] * 200001 + target[i]);
            int copies = it == available.end() ? 0 : it->second;
            if (copies > 0) {
                it->second = copies - 1;  // this copy is used up
                matched++;
            }
        }
        return n - matched;
    }
};
