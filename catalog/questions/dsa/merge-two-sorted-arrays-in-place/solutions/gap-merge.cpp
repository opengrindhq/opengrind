#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void mergeInPlace(vector<int>& first, vector<int>& second) {
        int n = first.size(), m = second.size();
        auto at = [&](int k) -> int& { return k < n ? first[k] : second[k - n]; };
        int gap = (n + m + 1) / 2;
        while (gap > 0) {
            for (int i = 0; i + gap < n + m; i++) {
                if (at(i) > at(i + gap)) swap(at(i), at(i + gap));
            }
            gap = (gap == 1) ? 0 : (gap + 1) / 2;
        }
    }
};
