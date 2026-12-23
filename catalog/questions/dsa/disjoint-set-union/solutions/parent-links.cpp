#include <utility>
#include <vector>
using namespace std;

class DisjointSet {
public:
    DisjointSet(int n) : parent(n), rank(n, 0), size(n, 1) {
        for (int i = 0; i < n; i++) parent[i] = i;
    }

    void unionByRank(int u, int v) {
        int ru = root(u), rv = root(v);
        if (ru == rv) return;
        if (rank[ru] < rank[rv]) swap(ru, rv);
        parent[rv] = ru;
        size[ru] += size[rv];
        if (rank[ru] == rank[rv]) rank[ru]++;
    }

    void unionBySize(int u, int v) {
        int ru = root(u), rv = root(v);
        if (ru == rv) return;
        if (size[ru] < size[rv]) swap(ru, rv);
        parent[rv] = ru;
        size[ru] += size[rv];
        if (rank[ru] == rank[rv]) rank[ru]++;
    }

    bool find(int u, int v) {
        int ru = root(u), rv = root(v);
        return ru == rv;
    }

private:
    vector<int> parent, rank, size;

    int root(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
};
