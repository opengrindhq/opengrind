#include <algorithm>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> relativeSortArray(vector<int>& arr1, vector<int>& arr2) {
        int last = arr2.size();
        unordered_map<int, int> rank;
        for (int i = 0; i < last; i++) rank[arr2[i]] = i;
        vector<pair<int, int>> ranked;
        for (int v : arr1) {
            // A value that arr2 never names ranks after every value it does.
            auto found = rank.find(v);
            int r = found == rank.end() ? last : found->second;
            ranked.push_back({r, v});
        }
        // Pairs compare by rank first, then by value, so the leftover values come out in ascending order.
        sort(ranked.begin(), ranked.end());
        vector<int> result;
        for (auto& pair : ranked) result.push_back(pair.second);
        return result;
    }
};
