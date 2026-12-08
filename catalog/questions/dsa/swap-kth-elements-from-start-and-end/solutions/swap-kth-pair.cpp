#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> swapKthFromEnds(vector<int>& arr, int k) {
        int n = arr.size();
        swap(arr[k - 1], arr[n - k]);
        return arr;
    }
};
