#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kthElement(vector<int>& a, vector<int>& b, int k) {
        if (a.size() > b.size()) swap(a, b);
        int m = a.size(), n = b.size();
        // a gives at least what b can't, and at most all it has or all k.
        int low = max(0, k - n), high = min(k, m);
        int i, j, nextA, lastB;
        while (low < high) {
            i = (low + high) / 2;
            j = k - i;
            nextA = a[i];
            lastB = b[j - 1];
            if (nextA < lastB) low = i + 1; // a smaller value was left behind in a: i is too few
            else high = i; // i is enough, so more is never needed
        }
        i = low;
        j = k - i;
        int lastA = i > 0 ? a[i - 1] : -1; // below every value: nothing taken here
        lastB = j > 0 ? b[j - 1] : -1;
        int best = max(lastA, lastB);
        return best;
    }
};
