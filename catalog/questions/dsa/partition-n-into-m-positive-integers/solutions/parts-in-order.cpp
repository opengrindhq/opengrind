#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> partitionIntoParts(int n, int m) {
        vector<vector<int>> out;
        vector<int> current;
        build(n, m, 1, current, out);
        return out;
    }

private:
    void build(int remaining, int partsLeft, int smallest, vector<int>& current, vector<vector<int>>& out) {
        if (partsLeft == 0) {
            if (remaining == 0) out.push_back(current);
            return;
        }
        for (int p = smallest; p <= remaining / partsLeft; p++) {
            current.push_back(p);
            build(remaining - p, partsLeft - 1, p, current, out);
            current.pop_back();
        }
    }
};
