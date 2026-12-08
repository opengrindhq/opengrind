#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxChunksToSorted(vector<int>& arr) {
        int n = arr.size();
        const int noValueAfter = INT_MAX;
        vector<int> smallestFrom(n + 1, noValueAfter);
        for (int i = n - 1; i >= 0; i--) {
            smallestFrom[i] = min(arr[i], smallestFrom[i + 1]);
        }
        int chunks = 0;
        int largest = -1;
        for (int i = 0; i < n; i++) {
            largest = max(largest, arr[i]);
            if (largest <= smallestFrom[i + 1]) {
                chunks++;
            }
        }
        return chunks;
    }
};
