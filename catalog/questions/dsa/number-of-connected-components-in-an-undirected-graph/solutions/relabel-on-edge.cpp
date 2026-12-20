#include <numeric>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countComponents(int n, vector<vector<int>>& edges) {
        vector<int> label(n);
        iota(label.begin(), label.end(), 0);
        for (auto& e : edges) {
            int a = e[0], b = e[1];
            int old = label[b], keep = label[a];
            if (old != keep) {
                for (int i = 0; i < n; i++) {
                    if (label[i] == old) {
                        label[i] = keep;
                    }
                }
            }
        }
        return unordered_set<int>(label.begin(), label.end()).size();
    }
};
