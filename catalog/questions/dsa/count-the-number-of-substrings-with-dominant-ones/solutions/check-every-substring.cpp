#include <string>
using namespace std;

class Solution {
public:
    int numberOfSubstrings(string s) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int zeros = 0;
            int ones = 0;
            for (int end = start; end < n; end++) {
                if (s[end] == '0') zeros++;
                else ones++;
                int need = zeros * zeros;
                if (ones >= need) total++;
            }
        }
        return total;
    }
};
