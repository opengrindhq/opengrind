#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxChunksToSorted(vector<int>& arr) {
        int n = arr.size();
        const int noValueAfter = INT_MAX;
        int chunks = 0;
        for (int i = 0; i < n; i++) {
            int leftLargest = arr[0];
            for (int j = 1; j <= i; j++) {
                leftLargest = max(leftLargest, arr[j]);
            }
            int rightSmallest = noValueAfter;
            for (int j = i + 1; j < n; j++) {
                rightSmallest = min(rightSmallest, arr[j]);
            }
            if (leftLargest <= rightSmallest) {
                chunks++;
            }
        }
        return chunks;
    }
};
