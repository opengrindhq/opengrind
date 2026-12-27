#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void mergeInPlace(vector<int>& first, vector<int>& second) {
        int n = first.size(), m = second.size();
        // The value at position k of the one long row: first, then second.
        auto at = [&](int k) -> int& { return k < n ? first[k] : second[k - n]; };
        int gap = (n + m + 1) / 2;
        while (gap > 0) {
            for (int i = 0; i + gap < n + m; i++) {
                int j = i + gap;
                int &a = at(i), &b = at(j);
                if (a > b) swap(a, b);
            }
            gap = (gap == 1) ? 0 : (gap + 1) / 2;
        }
    }
};
