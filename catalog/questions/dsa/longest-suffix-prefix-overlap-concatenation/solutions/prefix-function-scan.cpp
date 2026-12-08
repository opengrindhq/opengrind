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
        int m = b.size();
        vector<int> pi(m, 0);
        int k = 0;
        for (int i = 1; i < m; i++) {
            while (k > 0 && b[i] != b[k]) k = pi[k - 1];
            if (b[i] == b[k]) k++;
            pi[i] = k;
        }
        k = 0;
        for (char ch : a) {
            if (k == m) k = pi[k - 1];
            while (k > 0 && b[k] != ch) k = pi[k - 1];
            if (b[k] == ch) k++;
        }
        return k;
    }
};
