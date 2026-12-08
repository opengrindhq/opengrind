#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    void duplicateZeros(vector<int>& arr) {
        int n = arr.size();
        int zeros = count(arr.begin(), arr.end(), 0);
        int src = n - 1, dst = n - 1 + zeros;
        while (src >= 0) {
            if (dst < n) arr[dst] = arr[src];
            dst--;
            if (arr[src] == 0) {
                if (dst < n) arr[dst] = 0;
                dst--;
            }
            src--;
        }
    }
};
