#include <vector>
using namespace std;

class Solution {
public:
    int minMerges(vector<int>& arr) {
        vector<long long> a(arr.begin(), arr.end());
        int i = 0, j = (int)a.size() - 1, ops = 0;
        while (i < j) {
            long long first = a[i], last = a[j];
            if (first == last) {
                i++;
                j--;
            } else if (first < last) {
                a[i + 1] += first;
                i++;
                ops++;
            } else {
                a[j - 1] += last;
                j--;
                ops++;
            }
        }
        return ops;
    }
};
