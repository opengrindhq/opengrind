#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxValidPairs(vector<int>& arr1, vector<int>& arr2, int d) {
        sort(arr1.begin(), arr1.end());
        sort(arr2.begin(), arr2.end());
        size_t i = 0;
        int count = 0;
        for (int y : arr2) {
            while (i < arr1.size() && arr1[i] < y - d) {
                i++;
            }
            if (i < arr1.size() && arr1[i] <= y) {
                count++;
                i++;
            }
        }
        return count;
    }
};
