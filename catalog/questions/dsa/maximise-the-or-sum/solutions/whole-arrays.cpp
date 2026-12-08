#include <vector>
using namespace std;

class Solution {
public:
    int maxOrSum(vector<int>& arr1, vector<int>& arr2) {
        int a = 0, b = 0;
        for (int x : arr1) a |= x;
        for (int x : arr2) b |= x;
        return a + b;
    }
};
