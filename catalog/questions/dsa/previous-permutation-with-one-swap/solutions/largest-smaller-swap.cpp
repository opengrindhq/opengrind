#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> prevPermOpt1(vector<int>& arr) {
        int n = arr.size();
        // The last drop: everything after this place is in order.
        int i = n - 2;
        while (i >= 0 && arr[i] <= arr[i + 1]) i--;
        if (i < 0) return arr;
        // The rightmost value below arr[i], then the leftmost copy of it.
        int j = n - 1;
        while (arr[j] >= arr[i]) j--;
        while (j - 1 > i && arr[j - 1] == arr[j]) j--;
        vector<int> result = arr;
        swap(result[i], result[j]);
        return result;
    }
};
