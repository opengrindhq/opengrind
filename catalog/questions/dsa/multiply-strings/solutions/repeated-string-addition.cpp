#include <algorithm>
#include <string>
using namespace std;

class Solution {
    string addStrings(const string& a, const string& b) {
        int i = (int) a.size() - 1;
        int j = (int) b.size() - 1;
        int carry = 0;
        string out;
        while (i >= 0 || j >= 0 || carry > 0) {
            int x = i >= 0 ? a[i] - '0' : 0;
            int y = j >= 0 ? b[j] - '0' : 0;
            int sum = x + y + carry;
            carry = sum / 10;
            out += char('0' + sum % 10);
            i--;
            j--;
        }
        reverse(out.begin(), out.end());
        return out;
    }

public:
    string multiply(string num1, string num2) {
        string total = "0";
        int m = num2.size();
        for (int place = 0; place < m; place++) {
            int digit = num2[m - 1 - place] - '0';
            string partial = "0";
            for (int copy = 1; copy <= digit; copy++) {
                partial = addStrings(partial, num1);
            }
            // A digit one place further left is worth ten times more: one more zero.
            string shifted = partial + string(place, '0');
            total = addStrings(total, shifted);
        }
        size_t start = total.find_first_not_of('0');
        return start == string::npos ? "0" : total.substr(start);
    }
};
