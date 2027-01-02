#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string joinByOverlap(string str1, string str2) {
        int first = overlap(str1, str2);
        int second = overlap(str2, str1);
        return first >= second ? str1 + str2 : str2 + str1;
    }

private:
    // Longest prefix of b that is also a suffix of a.
    static int overlap(const string& a, const string& b) {
        int n = a.size(), m = b.size();
        for (int length = min(n, m); length > 0; length--) {
            int start = n - length;  // the suffix of this length begins here
            int same = 0;
            while (same < length && a[start + same] == b[same]) same++;
            int missing = length - same;  // letters not agreed on
            if (missing == 0) return length;
        }
        return 0;
    }
};
