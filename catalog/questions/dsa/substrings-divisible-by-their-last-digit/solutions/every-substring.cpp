#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long countSubstrings(string s) {
        long long total = 0;
        for (int end = 0; end < (int)s.size(); end++) {
            int d = s[end] - '0';
            vector<int> remainders;  // one for every substring that ends here, the shortest first
            if (d != 0) {
                int remainder = 0;
                int place = 1;  // what the digit at start is worth: 1, 10, 100, ... modulo d
                for (int start = end; start >= 0; start--) {
                    remainder = (remainder + (s[start] - '0') * place) % d;
                    place = place * 10 % d;
                    remainders.push_back(remainder);
                }
            }
            long long starts = count(remainders.begin(), remainders.end(), 0);
            total += starts;
        }
        return total;
    }
};
