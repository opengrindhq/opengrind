#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topKSimilar(vector<int>& ratings, vector<vector<int>>& edges, int target, int k) {
        vector<int> linked;
        for (auto& e : edges) {
            int a = e[0], b = e[1];
            if (a == target) linked.push_back(b);
            else if (b == target) linked.push_back(a);
        }
        vector<int> ranked = linked;
        sort(ranked.begin(), ranked.end(), [&](int x, int y) {
            if (ratings[x] != ratings[y]) return ratings[x] > ratings[y];
            return x < y;
        });
        vector<int> best(ranked.begin(), ranked.begin() + min(k, (int)ranked.size()));
        return best;
    }
};
