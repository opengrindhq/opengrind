#include <string>
using namespace std;

class Solution {
    bool isPalindrome(const string& piece) {
        int left = 0, right = (int)piece.size() - 1;
        while (left < right) {
            if (piece[left] != piece[right]) return false;
            left++;
            right--;
        }
        return true;
    }

public:
    string longestPalindrome(string s) {
        int n = s.size(), bestStart = 0, bestLength = 1;
        for (int start = 0; start < n; start++) {
            for (int end = start + 1; end <= n; end++) {
                string piece = s.substr(start, end - start);
                if (isPalindrome(piece) && (int)piece.size() > bestLength) {
                    bestStart = start;
                    bestLength = piece.size();
                }
            }
        }
        return s.substr(bestStart, bestLength);
    }
};
