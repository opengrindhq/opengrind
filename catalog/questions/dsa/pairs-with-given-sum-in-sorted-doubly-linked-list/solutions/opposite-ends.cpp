#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> pairsWithSum(vector<int>& values, int k) {
        int left = 0, right = (int)values.size() - 1;
        vector<vector<int>> result;
        while (left < right) {
            int low = values[left];
            int high = values[right];
            int total = low + high;
            if (total == k) {
                result.push_back({low, high});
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
