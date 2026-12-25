#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    bool isAdditiveNumber(string num) {
        int n = num.size();
        for (int firstLen = 1; firstLen < n; firstLen++) {
            if (num[0] == '0' && firstLen > 1) break;
            string first = num.substr(0, firstLen);
            for (int secondLen = 1; firstLen + secondLen < n; secondLen++) {
                if (num[firstLen] == '0' && secondLen > 1) break;
                string x = first;
                string y = num.substr(firstLen, secondLen);
                int pos = firstLen + secondLen;
                bool matched = false;
                while (pos < n) {
                    string needed = addDigits(x, y);
                    if (num.compare(pos, needed.size(), needed) != 0) break;
                    x = y;
                    y = needed;
                    pos += (int)needed.size();
                    matched = true;
                }
                if (matched && pos == n) return true;
            }
        }
        return false;
    }

private:
    // Adds two non-negative decimal numbers written as strings.
    static string addDigits(const string& a, const string& b) {
        string out;
        int i = (int)a.size() - 1, j = (int)b.size() - 1, carry = 0;
        while (i >= 0 || j >= 0 || carry) {
            int digitSum = carry;
            if (i >= 0) digitSum += a[i--] - '0';
            if (j >= 0) digitSum += b[j--] - '0';
            out.push_back(char('0' + digitSum % 10));
            carry = digitSum / 10;
        }
        reverse(out.begin(), out.end());
        return out;
    }
};
