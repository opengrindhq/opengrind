#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFinal(vector<int>& values) {
        int last = (int)values.size() - 1;
        int total = 0;
        for (int i = 0; i <= last; i += 2) {
            // An end can't be removed, so it always counts. Any other value counts only if it helps.
            bool isEnd = i == 0 || i == last;
            int gain = isEnd ? values[i] : max(0, values[i]);
            total += gain;
        }
        return total;
    }
};
