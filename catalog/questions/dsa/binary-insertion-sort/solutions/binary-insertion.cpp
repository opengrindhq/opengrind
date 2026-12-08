#include <vector>
using namespace std;

class Solution {
public:
    vector<int> binaryInsertionSort(vector<int>& values) {
        vector<int> a = values;
        for (int i = 1; i < (int)a.size(); i++) {
            int x = a[i];
            int lo = 0, hi = i;
            while (lo < hi) {
                int mid = lo + (hi - lo) / 2;
                if (a[mid] <= x) lo = mid + 1;
                else hi = mid;
            }
            for (int j = i; j > lo; j--) a[j] = a[j - 1];
            a[lo] = x;
        }
        return a;
    }
};
