#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // skipArr[parity][index] points at the next index that may still be unreached (cell = 2 * index + parity).
    vector<int> skipArr[2];

    int findFree(int par, int i) {
        vector<int>& arr = skipArr[par];
        int root = i;
        while (arr[root] != root) root = arr[root];
        while (arr[i] != root) {  // path compression
            int nextI = arr[i];
            arr[i] = root;
            i = nextI;
        }
        return root;
    }

    void take(int cell) {
        skipArr[cell % 2][cell / 2] = cell / 2 + 1;
    }

public:
    vector<int> minReverseOperations(int n, int p, vector<int>& banned, int k) {
        int size0 = (n + 1) / 2, size1 = n / 2;
        skipArr[0].resize(size0 + 1);
        skipArr[1].resize(size1 + 1);
        for (int i = 0; i <= size0; i++) skipArr[0][i] = i;
        for (int i = 0; i <= size1; i++) skipArr[1][i] = i;
        for (int c : banned) take(c);
        vector<int> dist(n, -1);
        dist[p] = 0;
        take(p);
        vector<int> order = {p};
        for (size_t head = 0; head < order.size(); head++) {
            int q = order[head];
            int moves = dist[q] + 1;
            int lo = max(0, q - k + 1);
            int hi = min(q, n - k);
            int par = ((k - 1 - q) % 2 + 2) % 2;
            int first = 2 * lo + k - 1 - q;
            int last = 2 * hi + k - 1 - q;
            int firstIdx = (first - par) / 2;
            int lastIdx = (last - par) / 2;
            int j = findFree(par, firstIdx);
            while (j <= lastIdx) {
                int cell = 2 * j + par;
                dist[cell] = moves;
                order.push_back(cell);
                take(cell);
                int after = j + 1;
                j = findFree(par, after);
            }
        }
        return dist;
    }
};
