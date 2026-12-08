#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxConnections(vector<int>& a, vector<int>& b) {
        int n = a.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int x, int y) { return a[x] < a[y]; });
        vector<int> tails;
        for (int i : order) {
            auto it = lower_bound(tails.begin(), tails.end(), b[i]);
            if (it == tails.end()) tails.push_back(b[i]);
            else *it = b[i];
        }
        return static_cast<int>(tails.size());
    }
};
