#include <array>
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
        vector<vector<int>> neighbours(n);
        for (int node = 0; node < n; node++) {
            int par = parent[node];
            if (par >= 0) {
                neighbours[node].push_back(par);
                neighbours[par].push_back(node);
            }
        }
        vector<int> cover(n);
        for (int i = 0; i < n; i++) cover[i] = covered(values[i]);
        vector<int> answer;
        for (int start = 0; start < n; start++) {
            vector<int> missing(n, 0);
            vector<array<int, 3>> stack = {{start, -1, cover[start]}};
            while (!stack.empty()) {
                auto [node, previous, s] = stack.back();
                stack.pop_back();
                missing[node] = smallestMissing(s);
                for (int next : neighbours[node])
                    if (next != previous) stack.push_back({next, node, s | cover[next]});
            }
            int total = 0;
            for (int prime : missing) total += prime;
            answer.push_back(total);
        }
        return answer;
    }
};
