#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> mergeSimilarItems(vector<vector<int>>& items1, vector<vector<int>>& items2) {
        map<int, int> totals;
        for (const auto& item : items1) {
            totals[item[0]] += item[1];
        }
        for (const auto& item : items2) {
            totals[item[0]] += item[1];
        }
        vector<vector<int>> result;
        for (const auto& entry : totals) {
            result.push_back({entry.first, entry.second});
        }
        return result;
    }
};
