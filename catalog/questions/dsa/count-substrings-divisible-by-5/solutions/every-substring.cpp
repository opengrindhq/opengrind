#include <string>
using namespace std;

class Solution {
public:
    long long countDivisibleByFive(string& s) {
        int n = (int)s.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            int rest = 0;
            for (int end = start; end < n; end++) {
                int digit = s[end] - '0';
                int value = rest * 10 + digit; // same remainder as the whole substring
                rest = value % 5;
                if (rest == 0) total += 1;
            }
        }
        return total;
    }
};
