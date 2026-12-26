#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortEvenOdd(vector<int>& nums) {
        vector<int> result = nums;
        int n = result.size();
        for (int start = 0; start < 2; start++) {
            bool descending = start == 1;
            vector<int> group;
            for (int i = start; i < n; i += 2) {
                group.push_back(result[i]);
            }
            int size = group.size();
            // Bubble sort the group: swap neighbours that are out of order.
            for (int end = size - 1; end > 0; end--) {
                for (int k = 0; k < end; k++) {
                    int left = group[k], right = group[k + 1];
                    bool outOfOrder = descending ? left < right : left > right;
                    if (outOfOrder) {
                        group[k] = right;
                        group[k + 1] = left;
                    }
                }
            }
            for (int k = 0; k < size; k++) {
                result[start + 2 * k] = group[k];
            }
        }
        return result;
    }
};
