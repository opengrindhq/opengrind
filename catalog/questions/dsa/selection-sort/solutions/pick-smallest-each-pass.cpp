#include <vector>
#include <utility>
using namespace std;

class Solution {
public:
    void selectionSort(vector<int>& arr) {
        int n = arr.size();
        for (int i = 0; i + 1 < n; i++) {
            int smallest = i;
            for (int j = i + 1; j < n; j++) {
                if (arr[j] < arr[smallest]) smallest = j;
            }
            swap(arr[i], arr[smallest]);
        }
    }
};
