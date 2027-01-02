#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findLatestStep(vector<int>& arr, int m) {
        int n = arr.size();
        vector<int> row(n + 1, 0); // row[i] is 1 once cell i is filled; cell 0 is not used
        int last = -1;
        for (int step = 1; step <= n; step++) {
            int pos = arr[step - 1];
            row[pos] = 1;
            // Read the whole row and measure every group in it.
            vector<int> sizes;
            int size = 0;
            for (int cell = 1; cell <= n; cell++) {
                if (row[cell] == 1) {
                    size++;
                } else if (size > 0) {
                    sizes.push_back(size);
                    size = 0;
                }
            }
            if (size > 0) sizes.push_back(size); // the group that reaches the end of the row
            if (find(sizes.begin(), sizes.end(), m) != sizes.end()) last = step;
        }
        return last;
    }
};
