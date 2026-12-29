#include <string>
using namespace std;

class Solution {
public:
    long long countSubstrings(string s, char c) {
        long long count = 0;
        int n = (int)s.size();
        for (int start = 0; start < n; start++) {
            if (s[start] != c) continue;
            for (int end = start; end < n; end++) {
                if (s[end] == c) count++;
            }
        }
        return count;
    }
};
