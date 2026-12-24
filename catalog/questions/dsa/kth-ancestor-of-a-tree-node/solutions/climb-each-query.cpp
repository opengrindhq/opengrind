#include <vector>
using namespace std;

class TreeAncestor {
    vector<int> parent;

public:
    TreeAncestor(int n, vector<int>& parent) : parent(parent) {}

    int getKthAncestor(int node, int k) {
        for (int step = 1; step <= k; step++) {
            node = parent[node];
            if (node == -1) break;
        }
        return node;
    }
};
