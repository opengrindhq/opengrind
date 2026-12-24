#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> intervalIntersection(vector<vector<int>>& firstList, vector<vector<int>>& secondList) {
        vector<vector<int>> result;
        for (const auto& first : firstList) {
            for (const auto& second : secondList) {
                int start = max(first[0], second[0]);  // the later start
                int end = min(first[1], second[1]);  // the earlier end
                if (start <= end) result.push_back({start, end});
            }
        }
        return result;
    }
};
