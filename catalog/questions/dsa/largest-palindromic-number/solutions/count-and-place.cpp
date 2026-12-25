#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestPalindromic(string num) {
        vector<int> counts(10, 0);
        for (char ch : num) {
            int digit = ch - '0';
            counts[digit]++;
        }
        // A pair puts one copy on each side, so the left half gets half of the copies, larger digits first.
        string left;
        for (int d = 9; d >= 1; d--) left.append(counts[d] / 2, char('0' + d));
        // Pairs of zeros go in only when another digit already stands in front of them.
        int zeroPairs = counts[0] / 2;
        if (!left.empty()) left.append(zeroPairs, '0');
        // The middle takes one spare copy: the largest digit with an odd count.
        string middle;
        for (int d = 9; d >= 0; d--) {
            if (counts[d] % 2 == 1) {
                middle = string(1, char('0' + d));
                break;
            }
        }
        if (left.empty()) return middle.empty() ? "0" : middle;
        string right(left.rbegin(), left.rend());
        return left + middle + right;
    }
};
