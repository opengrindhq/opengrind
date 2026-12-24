#include <vector>
using namespace std;

class Solution {
public:
    bool validMountainArray(vector<int>& arr) {
        int n = arr.size();
        int peak = 0;
        while (peak + 1 < n && arr[peak] < arr[peak + 1]) peak++;
        if (peak == 0 || peak == n - 1) return false;
        int end = peak;
        while (end + 1 < n && arr[end] > arr[end + 1]) end++;
        bool reached = end == n - 1;
        return reached;
    }
};
