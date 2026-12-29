#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> partitionIntoParts(int n, int m) {
        vector<vector<int>> result;
        vector<int> current;
        build(n, m, 1, current, result);
        return result;
    }

private:
    void build(int remaining, int partsLeft, int smallest, vector<int>& current, vector<vector<int>>& result) {
        if (partsLeft == 0) {
            if (remaining == 0) {
                vector<int> way = current;
                result.push_back(way);
            }
            return;
        }
        // The next part is the smallest of the parts left, so it is at most an even share of what remains.
        int share = remaining / partsLeft;
        for (int p = smallest; p <= share; p++) {
            current.push_back(p);
            build(remaining - p, partsLeft - 1, p, current, result);
            current.pop_back();
        }
    }
};
