#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kthElement(vector<int>& a, vector<int>& b, int k) {
        if (a.size() > b.size()) swap(a, b);
        int m = a.size(), n = b.size();
        int low = max(0, k - n), high = min(k, m);
        while (low < high) {
            int i = (low + high) / 2;
            if (a[i] < b[k - i - 1]) low = i + 1;
            else high = i;
        }
        int i = low, j = k - i;
        int best = -1;
        if (i > 0) best = a[i - 1];
        if (j > 0) best = max(best, b[j - 1]);
        return best;
    }
};
