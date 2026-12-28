#include <vector>
using namespace std;

class TreeLocks {
    vector<int> parent;
    vector<vector<int>> children;
    vector<int> owner;  // 0 means unlocked; users are 1 and up

public:
    TreeLocks(vector<int>& parent) : parent(parent), children(parent.size()), owner(parent.size(), 0) {
        for (int node = 1; node < (int)parent.size(); node++) children[parent[node]].push_back(node);
    }

    bool lock(int num, int user) {
        if (owner[num]) return false;
        owner[num] = user;
        return true;
    }

    bool unlock(int num, int user) {
        if (owner[num] != user) return false;
        owner[num] = 0;
        return true;
    }

    bool upgrade(int num, int user) {
        if (owner[num]) return false;
        for (int ancestor = parent[num]; ancestor != -1; ancestor = parent[ancestor]) {
            if (owner[ancestor]) return false;
        }
        // Walk the whole subtree below num, collecting the locked nodes.
        vector<int> lockedBelow;
        vector<int> waiting(children[num]);
        while (!waiting.empty()) {
            int node = waiting.back();
            waiting.pop_back();
            if (owner[node]) lockedBelow.push_back(node);
            for (int child : children[node]) waiting.push_back(child);
        }
        if (lockedBelow.empty()) return false;
        for (int node : lockedBelow) owner[node] = 0;
        owner[num] = user;
        return true;
    }
};
