#include <vector>
using namespace std;

class Solution {
public:
    int kthElement(vector<int>& a, vector<int>& b, int k) {
        int m = a.size(), n = b.size();
        int i = 0, j = 0;
        int last = -1;
        for (int taken = 1; taken <= k; taken++) {
            // Take from a when b is used up, or when a's front is no bigger.
            if (j >= n || (i < m && a[i] <= b[j])) {
                last = a[i];
                i++;
            } else {
                last = b[j];
                j++;
            }
        }
        return last;
    }
};
