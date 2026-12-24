#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> intervalIntersection(vector<vector<int>>& firstList, vector<vector<int>>& secondList) {
        vector<vector<int>> result;
        size_t i = 0, j = 0;
        while (i < firstList.size() && j < secondList.size()) {
            const auto& first = firstList[i];
            const auto& second = secondList[j];
            int start = max(first[0], second[0]);  // the later start
            int end = min(first[1], second[1]);  // the earlier end
            if (start <= end) result.push_back({start, end});
            // The range that ends first cannot meet any later range from the other list.
            if (first[1] < second[1]) i++;
            else j++;
        }
        return result;
    }
};
