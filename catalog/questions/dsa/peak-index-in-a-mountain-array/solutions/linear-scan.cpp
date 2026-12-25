#include <vector>
using namespace std;

class Solution {
public:
    int peakIndexInMountainArray(vector<int>& arr) {
        int n = (int)arr.size();
        for (int i = 0; i < n - 1; i++) {
            int value = arr[i], after = arr[i + 1];
            if (value > after) return i;  // the first fall: the list climbed all the way to here
        }
        return n - 1;  // never reached on a mountain
    }
};
