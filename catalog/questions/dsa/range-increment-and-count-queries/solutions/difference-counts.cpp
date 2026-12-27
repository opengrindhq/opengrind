#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countAtLeast(int n, vector<vector<int>>& ranges, vector<int>& queries) {
        int m = ranges.size();
        vector<int> marks(n + 1, 0);
        for (auto& r : ranges) {
            int left = r[0], past = r[1] + 1;
            marks[left]++;
            marks[past]--;
        }
        vector<int> freq(m + 2, 0);
        int coins = 0;
        for (int i = 0; i < n; i++) {
            coins += marks[i];
            freq[coins]++;
        }
        vector<int> atLeast(m + 2, 0);
        for (int top = m; top >= 0; top--) {
            int more = atLeast[top + 1];
            atLeast[top] = freq[top] + more;
        }
        vector<int> out;
        for (int x : queries) {
            int count = x <= m ? atLeast[x] : 0;
            out.push_back(count);
        }
        return out;
    }
};
