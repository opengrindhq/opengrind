#include <vector>
using namespace std;

class Solution {
public:
    int peakIndexInMountainArray(vector<int>& arr) {
        int n = (int)arr.size();
        for (int i = 0; i < n; i++) {
            // Each check stops at the first pair that breaks it.
            bool rising = true, falling = true;
            for (int j = 0; j < i && rising; j++) rising = arr[j] < arr[j + 1];
            for (int j = i; j < n - 1 && falling; j++) falling = arr[j] > arr[j + 1];
            if (rising && falling) return i;
        }
        return -1;
    }
};
