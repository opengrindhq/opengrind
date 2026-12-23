#include <vector>
using namespace std;

class DisjointSet {
public:
    DisjointSet(int n) : label(n) {
        for (int i = 0; i < n; i++) label[i] = i;
    }

    void unionByRank(int u, int v) {
        int keep = label[u], old = label[v];
        if (keep == old) return;
        for (int i = 0; i < (int)label.size(); i++) {
            if (label[i] == old) label[i] = keep;
        }
    }

    void unionBySize(int u, int v) {
        // Labels have no rank or size to compare, so both unions do the same work.
        int keep = label[u], old = label[v];
        if (keep == old) return;
        for (int i = 0; i < (int)label.size(); i++) {
            if (label[i] == old) label[i] = keep;
        }
    }

    bool find(int u, int v) {
        return label[u] == label[v];
    }

private:
    vector<int> label;
};
