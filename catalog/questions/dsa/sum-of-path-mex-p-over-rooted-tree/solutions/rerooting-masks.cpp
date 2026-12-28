#include <vector>
using namespace std;

static const int PRIMES[4] = {2, 3, 5, 7};

static int covered(int value) {
    // Bit i is set when PRIMES[i] divides the value.
    int s = 0;
    for (int i = 0; i < 4; i++)
        if (value % PRIMES[i] == 0) s |= 1 << i;
    return s;
}

static int smallestMissing(int s) {
    for (int i = 0; i < 4; i++)
        if (((s >> i) & 1) == 0) return PRIMES[i];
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
        vector<int> cover(n);
        for (int i = 0; i < n; i++) cover[i] = covered(values[i]);
        vector<int> order = {root};
        for (size_t k = 0; k < order.size(); k++) {
            int node = order[k];
            for (int child : children[node]) order.push_back(child);
        }

        // down[u][s]: nodes v in u's subtree whose path from u covers exactly the primes in set s
        vector<vector<int>> down(n, vector<int>(16, 0));
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            down[u][cover[u]] += 1;
            for (int child : children[u])
                for (int s = 0; s < 16; s++)
                    down[u][s | cover[u]] += down[child][s];
        }

        // out[c][s]: nodes v outside c's subtree whose path from c covers exactly set s
        vector<vector<int>> out(n, vector<int>(16, 0));
        for (int p : order) {
            vector<int> below(16, 0);
            for (int child : children[p])
                for (int s = 0; s < 16; s++) below[s] += down[child][s];
            for (int c : children[p]) {
                // rest[s]: the same count from p, for every node outside c's subtree
                vector<int> rest = out[p];
                rest[cover[p]] += 1;
                for (int s = 0; s < 16; s++) rest[s | cover[p]] += below[s] - down[c][s];
                for (int s = 0; s < 16; s++) out[c][s | cover[c]] += rest[s];
            }
        }

        vector<int> answer(n);
        for (int node = 0; node < n; node++) {
            int total = 0;
            for (int s = 0; s < 16; s++) total += (down[node][s] + out[node][s]) * smallestMissing(s);
            answer[node] = total;
        }
        return answer;
    }
};
