#include <vector>
using namespace std;

class Solution {
public:
    int maxOrSum(vector<int>& arr1, vector<int>& arr2) {
        int a = 0;  // the OR of arr1 so far
        int b = 0;  // the OR of arr2 so far
        for (int i = 0; i < (int)arr1.size(); i++) {
            a |= arr1[i];
            b |= arr2[i];
        }
        return a + b;
    }
};
