#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int commonElement(vector<vector<int>>& matrix) {
        unordered_map<int, int> counts;
        int rows = matrix.size();
        for (auto& row : matrix) {
            unordered_set<int> seen(row.begin(), row.end());
            for (int value : seen) {
                if (++counts[value] == rows) return value;
            }
        }
        return -1;
    }
};
