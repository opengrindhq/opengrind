#include <string>
using namespace std;

class Solution {
public:
    int minOperations(string s) {
        size_t first = s.find('1');
        if (first == string::npos) return 0;
        int ones = 0;
        for (char c : s) {
            if (c == '1') ones++;
        }
        return ones + (int)(s.size() - first) - 1;
    }
};
