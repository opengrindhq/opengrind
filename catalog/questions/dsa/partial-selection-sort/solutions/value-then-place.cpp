#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> partialSelectionSort(vector<int>& nums, int passes) {
        vector<int> a = nums;
        int n = a.size();
        for (int k = 0; k < passes; k++) {
            // Walk 1: the smallest value from position k onward.
            int least = a[k];
            for (int j = k + 1; j < n; j++) {
                if (a[j] < least) least = a[j];
            }
            // Walk 2: the first position from k onward that holds it.
            int place = k;
            while (a[place] != least) place++;
            swap(a[k], a[place]);
        }
        return a;
    }
};
