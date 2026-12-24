#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestMountain(vector<int>& arr) {
        int n = arr.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int top = start;
            while (top + 1 < n && arr[top + 1] > arr[top]) {
                top++;
            }
            int end = top;
            while (end + 1 < n && arr[end + 1] < arr[end]) {
                end++;
            }
            if (top > start && end > top) {
                int length = end - start + 1;
                best = max(best, length);
            }
        }
        return best;
    }
};
