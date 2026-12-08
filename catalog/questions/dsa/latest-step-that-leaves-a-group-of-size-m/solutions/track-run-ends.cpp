#include <vector>
using namespace std;

class Solution {
public:
    int findLatestStep(vector<int>& arr, int m) {
        int n = arr.size();
        // length[i] is only read at the two ends of a run, where it holds that run's size.
        vector<int> length(n + 2, 0);
        int exact = 0;
        int last = -1;
        for (int step = 1; step <= n; step++) {
            int pos = arr[step - 1];
            int left = length[pos - 1];
            int right = length[pos + 1];
            if (left == m) exact--;
            if (right == m) exact--;
            int total = left + right + 1;
            length[pos - left] = total;
            length[pos + right] = total;
            if (total == m) exact++;
            if (exact > 0) last = step;
        }
        return last;
    }
};
