#include <string>
using namespace std;

class Solution {
public:
    int repeatedStringMatch(string a, string b) {
        int n = a.size(), m = b.size();
        for (int start = 0; start < n; start++) {
            int matched = 0;
            while (matched < m && b[matched] == a[(start + matched) % n]) matched++;
            if (matched == m) {
                int copies = (start + m + n - 1) / n;
                return copies;
            }
        }
        return -1;
    }
};
