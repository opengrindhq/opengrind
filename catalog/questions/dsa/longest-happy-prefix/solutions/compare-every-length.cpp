#include <string>
using namespace std;

class Solution {
public:
    string longestPrefix(string s) {
        int n = s.size();
        for (int k = n - 1; k > 0; k--) {
            // Compare the prefix of length k with the suffix of length k, one letter at a time.
            int start = n - k;
            int same = 0;
            while (same < k && s[same] == s[start + same]) {
                same++;
            }
            if (same == k) {
                return s.substr(0, k);
            }
        }
        return "";
    }
};
