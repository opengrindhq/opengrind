#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> swapKthFromEnds(vector<int>& arr, int k) {
        int n = arr.size();
        int start = k - 1, end = n - k;
        swap(arr[start], arr[end]);
        return arr;
    }
};
