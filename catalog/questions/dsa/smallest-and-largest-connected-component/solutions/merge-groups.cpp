#include <algorithm>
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
        for (auto& edge : edges) {
            int u = edge[0], v = edge[1];
            for (int end : edge) {
                if (!parent.count(end)) {
                    parent[end] = end;
                    size[end] = 1;
                }
            }
            int ru = find(parent, u), rv = find(parent, v);
            if (ru != rv) {
                if (size[ru] < size[rv]) swap(ru, rv);
                int kept = size[ru], moved = size[rv];
                int total = kept + moved;
                parent[rv] = ru;
                size[ru] = total;
            }
        }
        int smallest = (int)parent.size(), largest = 0;  // no group is bigger than all the nodes
        for (auto& entry : parent) {
            int node = entry.first, above = entry.second;
            int count = size[node];
            if (above == node && count >= 2) {
                smallest = min(smallest, count);
                largest = max(largest, count);
            }
        }
        return {smallest, largest};
    }
};
