#include <string>
using namespace std;

class Solution {
public:
    int countZeroSquareSubstrings(string s) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int ones = 0;
            for (int end = start; end < n; end++) {
                if (s[end] == '1') ones++;
                int length = end - start + 1;
                int zeros = length - ones;
                int needed = ones * ones;
                if (zeros == needed) total++;
            }
        }
        return total;
    }
};
