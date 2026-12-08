#include <vector>
using namespace std;

class Solution {
public:
    int sumMaxMin(vector<int>& arr) {
        int lo = arr[0], hi = arr[0];
        for (size_t i = 1; i < arr.size(); i++) {
            if (arr[i] < lo) lo = arr[i];
            else if (arr[i] > hi) hi = arr[i];
        }
        return lo + hi;
    }
};
