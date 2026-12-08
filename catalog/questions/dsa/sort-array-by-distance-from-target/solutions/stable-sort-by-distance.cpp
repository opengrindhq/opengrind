#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortByDistance(vector<int>& arr, int m) {
        stable_sort(arr.begin(), arr.end(), [m](int a, int b) { return abs(a - m) < abs(b - m); });
        return arr;
    }
};
