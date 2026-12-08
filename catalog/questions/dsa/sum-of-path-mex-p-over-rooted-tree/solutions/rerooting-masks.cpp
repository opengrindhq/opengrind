#include <vector>
using namespace std;

static int bitOf(int x) {
    const int primes[4] = {2, 3, 5, 7};
    int m = 0;
    for (int i = 0; i < 4; i++)
        if (x % primes[i] == 0) m |= 1 << i;
    return m;
}

static int mexOf(int mask) {
    const int primes[4] = {2, 3, 5, 7};
    for (int i = 0; i < 4; i++)
        if (((mask >> i) & 1) == 0) return primes[i];
    return 11;
}

class Solution {
public:
    vector<int> sumPathMexP(vector<int>& parent, vector<int>& values) {
        int n = values.size();
        vector<vector<int>> children(n);
        int root = 0;
        for (int node = 0; node < n; node++) {
            if (parent[node] < 0) root = node;
            else children[parent[node]].push_back(node);
        }
        vector<int> bit(n);
        for (int i = 0; i < n; i++) bit[i] = bitOf(values[i]);
        vector<int> order = {root};
        for (size_t k = 0; k < order.size(); k++)
            for (int c : children[order[k]]) order.push_back(c);
        vector<vector<int>> down(n, vector<int>(16, 0));
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            down[u][bit[u]] += 1;
            for (int c : children[u])
                for (int m = 0; m < 16; m++)
                    down[u][m | bit[u]] += down[c][m];
        }
        vector<vector<int>> out(n, vector<int>(16, 0));
        for (int p : order) {
            if (children[p].empty()) continue;
            vector<int> total(16, 0);
            for (int c : children[p])
                for (int m = 0; m < 16; m++) total[m] += down[c][m];
            for (int c : children[p]) {
                int bc = bit[c], bp = bit[p];
                out[c][bc | bp] += 1;
                for (int m = 0; m < 16; m++) {
                    out[c][bc | m] += out[p][m];
                    out[c][bc | bp | m] += total[m] - down[c][m];
                }
            }
        }
        vector<int> res(n);
        for (int u = 0; u < n; u++) {
            int s = 0;
            for (int m = 0; m < 16; m++) s += (down[u][m] + out[u][m]) * mexOf(m);
            res[u] = s;
        }
        return res;
    }
};
