#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topKSimilar(vector<int>& ratings, vector<vector<int>>& edges, int target, int k) {
        vector<int> linked;
        for (auto& e : edges) {
            if (e[0] == target) linked.push_back(e[1]);
            else if (e[1] == target) linked.push_back(e[0]);
        }
        sort(linked.begin(), linked.end(), [&](int x, int y) {
            if (ratings[x] != ratings[y]) return ratings[x] > ratings[y];
            return x < y;
        });
        if ((int)linked.size() > k) linked.resize(k);
        return linked;
    }
};
