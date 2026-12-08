#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestPalindromic(string num) {
        vector<int> counts(10, 0);
        for (char ch : num) counts[ch - '0']++;
        string left;
        for (int d = 9; d >= 1; d--) left.append(counts[d] / 2, char('0' + d));
        if (!left.empty()) left.append(counts[0] / 2, '0');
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
