#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countKConstraintSubstrings(string s, int k) {
        int n = s.size();
        vector<int> zeros(n + 1, 0), ones(n + 1, 0);
        for (int i = 0; i < n; i++) {
            zeros[i + 1] = zeros[i] + (s[i] == '0');
            ones[i + 1] = ones[i] + (s[i] == '1');
        }
        long long total = 0;
        int firstZero = 0, firstOne = 0;
        for (int end = 0; end < n; end++) {
            while (zeros[end + 1] - zeros[firstZero] > k) {
                firstZero++;
            }
            while (ones[end + 1] - ones[firstOne] > k) {
                firstOne++;
            }
            int start = min(firstZero, firstOne);  // one limit is enough, so the smaller edge decides
            int good = end - start + 1;
            total += good;
        }
        return (int)total;
    }
};
