#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> mergeSimilarItems(vector<vector<int>>& items1, vector<vector<int>>& items2) {
        vector<vector<int>> items = items1;
        items.insert(items.end(), items2.begin(), items2.end());
        map<int, int> totals;  // keeps its values in increasing order
        for (const auto& item : items) {
            int value = item[0], weight = item[1];
            int before = totals.count(value) ? totals[value] : 0;
            int total = before + weight;
            totals[value] = total;
        }
        vector<vector<int>> result;
        for (const auto& [key, kept] : totals) {
            result.push_back({key, kept});
        }
        return result;
    }
};
