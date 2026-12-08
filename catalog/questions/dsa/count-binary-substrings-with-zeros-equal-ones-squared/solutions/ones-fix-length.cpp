#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countZeroSquareSubstrings(string s) {
        int n = s.size();
        vector<int> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + (s[i] == '1');
        int total = 0;
        for (int k = 1; k * (k + 1) <= n; k++) {
            int length = k * (k + 1);
            for (int start = 0; start + length <= n; start++)
                if (prefix[start + length] - prefix[start] == k) total++;
        }
        return total;
    }
};
