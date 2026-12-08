#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minOperations(string s) {
        int mismatches = 0;
        for (size_t i = 0; i < s.size(); i++) {
            char expected = i % 2 == 0 ? '0' : '1';
            if (s[i] != expected) mismatches++;
        }
        return min(mismatches, (int)s.size() - mismatches);
    }
};
