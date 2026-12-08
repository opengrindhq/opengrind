#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> pairsWithSum(vector<int>& values, int k) {
        int left = 0, right = (int)values.size() - 1;
        vector<vector<int>> result;
        while (left < right) {
            int total = values[left] + values[right];
            if (total == k) {
                result.push_back({values[left], values[right]});
                left++;
                right--;
            } else if (total < k) {
                left++;
            } else {
                right--;
            }
        }
        return result;
    }
};
