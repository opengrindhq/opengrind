#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int fewestInsertions(vector<int>& target, vector<int>& arr) {
        int m = target.size();
        // kept[j]: longest common subsequence of the values read so far and the first j of target
        vector<int> kept(m + 1, 0), row(m + 1, 0);
        for (int value : arr) {
            for (int j = 1; j <= m; j++) {
                if (target[j - 1] == value) row[j] = kept[j - 1] + 1;
                else row[j] = max(kept[j], row[j - 1]);
            }
            swap(kept, row);
        }
        return m - kept[m];
    }
};
