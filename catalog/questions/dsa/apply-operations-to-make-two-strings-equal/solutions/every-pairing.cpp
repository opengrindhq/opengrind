#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(string s1, string s2, int x) {
        vector<int> diffs;
        for (int i = 0; i < (int)s1.size(); i++) {
            if (s1[i] != s2[i]) diffs.push_back(i);
        }
        if (diffs.size() % 2 == 1) return -1;
        return cheapest(diffs, x);
    }

private:
    // The least cost that clears every difference in `rest`.
    int cheapest(const vector<int>& rest, int x) {
        if (rest.empty()) return 0;
        int first = rest[0];
        int best = -1;
        for (int i = 1; i < (int)rest.size(); i++) {
            int partner = rest[i];
            int cost = min(x, partner - first);
            vector<int> others;
            for (int j = 1; j < (int)rest.size(); j++) {
                if (j != i) others.push_back(rest[j]);
            }
            int after = cheapest(others, x);
            int total = cost + after;
            if (best == -1 || total < best) best = total;
        }
        return best;
    }
};
