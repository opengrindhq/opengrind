#include <vector>
using namespace std;

class Solution {
public:
    int minMerges(vector<int>& arr) {
        vector<long long> a(arr.begin(), arr.end());
        int i = 0, j = (int)a.size() - 1, ops = 0;
        while (i < j) {
            if (a[i] == a[j]) {
                i++;
                j--;
            } else if (a[i] < a[j]) {
                a[i + 1] += a[i];
                i++;
                ops++;
            } else {
                a[j - 1] += a[j];
                j--;
                ops++;
            }
        }
        return ops;
    }
};
