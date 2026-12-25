#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void buildMaxHeap(vector<int>& arr) {
        int n = arr.size();
        for (int i = 1; i < n; i++) {
            // arr[0..i-1] is already a max-heap. The value at i joins it at the bottom.
            int j = i;
            while (j > 0) {
                int parent = (j - 1) / 2;
                if (arr[parent] >= arr[j]) break;
                swap(arr[parent], arr[j]);
                j = parent;
            }
        }
    }
};
