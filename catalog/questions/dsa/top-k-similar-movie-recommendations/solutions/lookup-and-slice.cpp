#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topKRecommendations(vector<vector<int>>& similar, int clicked, int k) {
        const vector<int>& row = similar[clicked];
        int take = min((int)row.size(), k);
        return vector<int>(row.begin(), row.begin() + take);
    }
};
