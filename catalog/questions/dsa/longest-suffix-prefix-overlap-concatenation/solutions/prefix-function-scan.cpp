#include <string>
#include <vector>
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
        vector<int> fail = failTable(b);
        int k = 0;
        int start = 0;
        for (int i = 0; i < n; i++) {
            if (k == m) k = fail[k - 1];
            while (k > 0 && b[k] != a[i]) k = fail[k - 1];
            if (b[k] == a[i]) k++;
            start = i - k + 1;  // the earliest start in a that still fits b
        }
        return n - start;
    }

    // table[i] is the length of the longest shorter prefix of s that also ends at letter i.
    static vector<int> failTable(const string& s) {
        int n = s.size();
        vector<int> table(n, 0);
        int k = 0;
        for (int i = 1; i < n; i++) {
            while (k > 0 && s[i] != s[k]) k = table[k - 1];
            if (s[i] == s[k]) k++;
            table[i] = k;
        }
        return table;
    }
};
