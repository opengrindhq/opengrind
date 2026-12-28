#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minInteger(string num, int k) {
        int n = num.size();
        // Fenwick tree over the original positions: 1 while the digit there is still unplaced.
        vector<int> tree(n + 1, 0);
        // Original positions of each digit, earliest first. head[d] is the next one to place.
        vector<vector<int>> where(10);
        vector<size_t> head(10, 0);
        for (int i = 0; i < n; i++) {
            update(tree, i, 1);
            where[num[i] - '0'].push_back(i);
        }
        string out;
        for (int step = 0; step < n; step++) {
            for (int d = 0; d < 10; d++) {
                if (head[d] < where[d].size()) {
                    int p = where[d][head[d]];
                    int cost = unplacedBefore(tree, p);
                    bool affordable = cost <= k;
                    if (affordable) {
                        k -= cost;
                        head[d]++;
                        update(tree, p, -1);
                        out.push_back(static_cast<char>('0' + d));
                        break;
                    }
                }
            }
        }
        return out;
    }

    void update(vector<int>& tree, int i, int delta) {
        for (int j = i + 1; j < (int)tree.size(); j += j & -j) {
            tree[j] += delta;
        }
    }

    int unplacedBefore(const vector<int>& tree, int p) {
        int total = 0;
        for (int j = p; j > 0; j -= j & -j) {
            total += tree[j];
        }
        return total;
    }
};
