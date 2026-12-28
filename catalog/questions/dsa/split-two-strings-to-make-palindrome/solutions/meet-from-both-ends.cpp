#include <string>
using namespace std;

class Solution {
public:
    bool checkPalindromeFormation(string a, string b) {
        return canMeet(a, b) || canMeet(b, a);
    }

private:
    // x gives the left piece and y gives the right piece.
    bool canMeet(const string& x, const string& y) {
        int i = 0, j = (int)x.size() - 1;
        while (i < j) {
            char left = x[i], right = y[j];
            if (left != right) {
                // No cut may use both letters, so the middle comes whole from x or whole from y.
                return isPalindrome(x, i, j) || isPalindrome(y, i, j);
            }
            i++;
            j--;
        }
        return true;
    }

    bool isPalindrome(const string& s, int lo, int hi) {
        while (lo < hi) {
            char first = s[lo], last = s[hi];
            if (first != last) return false;
            lo++;
            hi--;
        }
        return true;
    }
};
