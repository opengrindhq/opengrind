#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> stoneMoves(vector<int>& stones) {
        vector<int> s = stones;
        sort(s.begin(), s.end());
        int n = s.size();
        int most = max(s[n - 2] - s[0] - (n - 2), s[n - 1] - s[1] - (n - 2));
        int least = n;
        int j = 0;
        for (int i = 0; i < n; i++) {
            int end = s[i] + n - 1;
            while (j + 1 < n && s[j + 1] <= end) j++;
            int count = j - i + 1;
            int moves = (count == n - 1 && s[j] - s[i] + 1 == n - 1) ? 2 : n - count;
            least = min(least, moves);
        }
        return {least, most};
    }
};
