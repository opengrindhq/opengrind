#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mergeSort(vector<int>& nums) {
        vector<int> result = nums;
        for (int i = 1; i < (int)result.size(); i++) {
            int value = result[i];
            int j = i - 1;
            while (j >= 0 && result[j] > value) {
                result[j + 1] = result[j];
                j--;
            }
            result[j + 1] = value;
        }
        return result;
    }
};
