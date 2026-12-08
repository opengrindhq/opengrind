#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int secondMostFrequent(vector<int>& nums) {
        map<int, int> counts;
        for (int x : nums) counts[x]++;
        vector<pair<int, int>> ranked;
        for (auto& p : counts) ranked.push_back({-p.second, p.first});
        sort(ranked.begin(), ranked.end());
        return ranked[1].second;
    }
};
