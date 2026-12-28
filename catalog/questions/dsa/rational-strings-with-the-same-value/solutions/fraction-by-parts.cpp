#include <numeric>
#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    bool isRationalEqual(string s, string t) {
        return toFraction(s) == toFraction(t);
    }

private:
    static long long powerOfTen(int e) {
        long long p = 1;
        for (int i = 0; i < e; i++) {
            p *= 10;
        }
        return p;
    }

    static pair<long long, long long> toFraction(const string& text) {
        string plain = text, repeating;
        size_t open = text.find('(');
        if (open != string::npos) {
            plain = text.substr(0, open);
            repeating = text.substr(open + 1, text.size() - open - 2);
        }
        string whole = plain, digits;
        size_t dot = plain.find('.');
        if (dot != string::npos) {
            whole = plain.substr(0, dot);
            digits = plain.substr(dot + 1);
        }
        int a = (int)digits.size(), b = (int)repeating.size();
        // shift copies of the number have the dot right before the block, and head before the dot.
        long long shift = powerOfTen(a);
        long long head = stoll(whole + digits);
        long long num, den;
        if (b == 0) {
            num = head;
            den = shift;
        } else {
            // The block alone is worth block / nines, with one nine for each of its digits.
            long long block = stoll(repeating);
            long long nines = powerOfTen(b) - 1;
            den = shift * nines;
            num = head * nines + block;
        }
        long long g = gcd(num, den);
        long long lowDen = den / g;
        long long lowNum = num / g;
        return make_pair(lowNum, lowDen);
    }
};
