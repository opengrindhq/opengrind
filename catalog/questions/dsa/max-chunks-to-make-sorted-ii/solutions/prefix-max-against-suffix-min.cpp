#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxChunksToSorted(vector<int>& arr) {
        int n = arr.size();
        const int noValueAfter = INT_MAX;
        vector<int> smallestFrom(n + 1, noValueAfter);
        for (int j = n - 1; j >= 0; j--) {
            int smallestFurther = smallestFrom[j + 1];
            smallestFrom[j] = min(arr[j], smallestFurther);
        }
        int chunks = 0;
        int largest = -1;
        for (int i = 0; i < n; i++) {
            largest = max(largest, arr[i]);
            int smallestAfter = smallestFrom[i + 1];
            if (largest <= smallestAfter) {
                chunks++;
            }
        }
        return chunks;
    }
};
