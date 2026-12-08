#include <vector>
using namespace std;

class Solution {
public:
    int numberOfComponents(vector<vector<int>>& properties, int k) {
        int n = properties.size();
        vector<vector<bool>> present(n, vector<bool>(101, false));
        for (int i = 0; i < n; i++)
            for (int v : properties[i]) present[i][v] = true;

        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;

        int components = n;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int common = 0;
                for (int v = 1; v <= 100; v++)
                    if (present[i][v] && present[j][v]) common++;
                if (common >= k) {
                    int a = find(parent, i), b = find(parent, j);
                    if (a != b) {
                        parent[a] = b;
                        components--;
                    }
                }
            }
        }
        return components;
    }

private:
    int find(vector<int>& parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
};
