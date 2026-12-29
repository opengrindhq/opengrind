#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> mergeSimilarItems(vector<vector<int>>& items1, vector<vector<int>>& items2) {
        vector<vector<int>> items = items1;
        items.insert(items.end(), items2.begin(), items2.end());
        vector<vector<int>> merged;
        for (const auto& item : items) {
            int value = item[0], weight = item[1];
            size_t place = 0;
            while (place < merged.size() && merged[place][0] != value) {
                place++;
            }
            if (place == merged.size()) {
                merged.push_back({value, 0});
            }
            merged[place][1] += weight;
        }
        sort(merged.begin(), merged.end());
        return merged;
    }
};
