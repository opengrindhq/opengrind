#include <algorithm>
#include <initializer_list>
#include <map>
#include <vector>
using namespace std;

class Solution {
    int find(map<int, int>& parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

public:
    vector<int> componentSizeRange(vector<vector<int>>& edges) {
        map<int, int> parent, size;
        for (auto& e : edges) {
            int u = e[0], v = e[1];
            for (int w : {u, v}) {
                if (!parent.count(w)) {
                    parent[w] = w;
                    size[w] = 1;
                }
            }
            int ru = find(parent, u), rv = find(parent, v);
            if (ru != rv) {
                if (size[ru] < size[rv]) swap(ru, rv);
                parent[rv] = ru;
                size[ru] += size[rv];
            }
        }
        vector<int> sizes;
        for (auto& kv : parent)
            if (kv.second == kv.first && size[kv.first] >= 2) sizes.push_back(size[kv.first]);
        return {*min_element(sizes.begin(), sizes.end()), *max_element(sizes.begin(), sizes.end())};
    }
};
