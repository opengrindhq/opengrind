#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> pairsWithSum(vector<int>& values, int k) {
        int n = (int)values.size();
        vector<vector<int>> result;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = values[i] + values[j];
                if (total == k) {
                    result.push_back({values[i], values[j]});
                }
            }
        }
        return result;
    }
};
