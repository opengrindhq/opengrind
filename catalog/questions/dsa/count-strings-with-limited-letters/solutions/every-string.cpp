#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int countStrings(int n) {
        string s(n, 'a');
        long long total = 0;
        for (char first : string("abc")) {
            s[0] = first;
            long long kept = countRest(s, 1);  // valid strings that start with this letter
            total += kept;
        }
        return (int)(total % 1000000007LL);
    }

private:
    // Fills every place from k on in every way, and counts the valid strings.
    long long countRest(string& s, int k) {
        if (k == (int)s.size())
            return count(s.begin(), s.end(), 'b') <= 1 && count(s.begin(), s.end(), 'c') <= 2 ? 1 : 0;
        long long kept = 0;
        for (char next : {'a', 'b', 'c'}) {
            s[k] = next;
            kept += countRest(s, k + 1);
        }
        return kept;
    }
};
