#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    char findTheDifference(string s, string t) {
        string sorted_s = s;
        string sorted_t = t;
        sort(sorted_s.begin(), sorted_s.end());
        sort(sorted_t.begin(), sorted_t.end());
        for (size_t i = 0; i < sorted_s.size(); i++) {
            if (sorted_s[i] != sorted_t[i]) {
                return sorted_t[i];
            }
        }
        // The sorted copies agree on every position of s, so the added letter sorts last.
        return sorted_t.back();
    }
};
