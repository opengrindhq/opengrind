#include <utility>
#include <vector>
using namespace std;

class DisjointSet {
public:
    DisjointSet(int n) : parent(n), rnk(n, 0), sz(n, 1) {
        for (int i = 0; i < n; i++) parent[i] = i;
    }

    void unionByRank(int u, int v) {
        int ru = root(u), rv = root(v);
        if (ru == rv) return;
        if (rnk[ru] < rnk[rv]) swap(ru, rv);
        parent[rv] = ru;
        sz[ru] += sz[rv];
        if (rnk[ru] == rnk[rv]) rnk[ru]++;
    }

    void unionBySize(int u, int v) {
        int ru = root(u), rv = root(v);
        if (ru == rv) return;
        if (sz[ru] < sz[rv]) swap(ru, rv);
        parent[rv] = ru;
        sz[ru] += sz[rv];
        if (rnk[ru] == rnk[rv]) rnk[ru]++;
    }

    bool find(int u, int v) {
        return root(u) == root(v);
    }

private:
    vector<int> parent, rnk, sz;

    int root(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
};
