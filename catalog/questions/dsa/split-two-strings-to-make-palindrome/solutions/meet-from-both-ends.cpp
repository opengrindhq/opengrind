#include <string>
using namespace std;

class Solution {
public:
    bool checkPalindromeFormation(string a, string b) {
        return canMeet(a, b) || canMeet(b, a);
    }

private:
    bool canMeet(const string& x, const string& y) {
        int i = 0, j = (int)x.size() - 1;
        while (i < j && x[i] == y[j]) {
            i++;
            j--;
        }
        if (i >= j) return true;
        return isPalindrome(x, i, j) || isPalindrome(y, i, j);
    }

    bool isPalindrome(const string& s, int i, int j) {
        while (i < j) {
            if (s[i] != s[j]) return false;
            i++;
            j--;
        }
        return true;
    }
};
