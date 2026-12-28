#include <vector>
using namespace std;

class Solution {
public:
    bool hasPairWithSum(vector<int>& arr, int k) {
        int n = arr.size();
        // Read from the smallest value, wrapping past the end, and arr is in sorted order.
        int start = 0;
        for (int i = 1; i < n; i++) {
            if (arr[i] < arr[start]) start = i;
        }
        // lo and hi count steps from start; the modulo turns them into positions in arr.
        int lo = 0, hi = n - 1;
        while (lo < hi) {
            int lowPos = (start + lo) % n;
            int highPos = (start + hi) % n;
            int low = arr[lowPos], high = arr[highPos];
            int total = low + high;
            if (total == k) return true;
            if (total < k) lo++;
            else hi--;
        }
        return false;
    }
};
