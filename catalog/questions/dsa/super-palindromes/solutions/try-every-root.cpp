#include <string>
using namespace std;

class Solution {
    static bool isPalindrome(long long v) {
        string s = to_string(v);
        return s == string(s.rbegin(), s.rend());
    }

public:
    int superpalindromesInRange(string left, string right) {
        long long low = stoll(left), high = stoll(right);
        int count = 0;
        long long root = 1;
        while (root * root <= high) {
            long long square = root * root;
            bool rootSame = isPalindrome(root);
            bool squareSame = isPalindrome(square);
            if (square >= low && rootSame && squareSame) count++;
            root++;
        }
        return count;
    }
};
