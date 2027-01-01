#include <vector>
#include <string>
using namespace std;

class Solution {
public:
    int findRoot(vector<int>& parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    bool canFormCircle(vector<string>& words) {
        vector<int> outDeg(26, 0), inDeg(26, 0), parent(26), used(26, 0);
        for (int i = 0; i < 26; i++) parent[i] = i;
        for (const string& w : words) {
            int a = w.front() - 'a', b = w.back() - 'a';
            outDeg[a]++;
            inDeg[b]++;
            used[a] = used[b] = 1;
            int rootA = findRoot(parent, a), rootB = findRoot(parent, b);
            parent[rootA] = rootB;  // no change when they are already one group
        }
        for (int c = 0; c < 26; c++)
            if (outDeg[c] != inDeg[c]) return false;
        int root = -1;
        for (int c = 0; c < 26; c++) {
            if (!used[c]) continue;
            int r = findRoot(parent, c);
            if (root == -1) root = r;
            else if (r != root) return false;
        }
        return true;
    }
};
