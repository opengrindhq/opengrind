#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sharedPropertyIds(vector<vector<int>>& elements) {
        vector<map<int, int>> counts(3);
        for (auto& row : elements) {
            for (int p = 0; p < 3; p++) counts[p][row[p + 1]]++;
        }
        vector<int> result;
        for (auto& row : elements) {
            for (int p = 0; p < 3; p++) {
                int count = counts[p][row[p + 1]];
                if (count > 1) {
                    result.push_back(row[0]);
                    break;
                }
            }
        }
        sort(result.begin(), result.end());
        return result;
    }
};
