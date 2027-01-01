#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countZeroSquareSubstrings(string s) {
        int n = s.size();
        vector<int> prefix(n + 1, 0);
        int seen = 0;
        for (int i = 0; i < n; i++) {
            if (s[i] == '1') seen++;
            prefix[i + 1] = seen;
        }
        int total = 0;
        for (int k = 1; k <= n; k++) {
            int zeros = k * k;
            int length = k + zeros;
            if (length > n) break;
            for (int start = 0; start + length <= n; start++) {
                int end = start + length;
                int ones = prefix[end] - prefix[start];
                if (ones == k) total++;
            }
        }
        return total;
    }
};
