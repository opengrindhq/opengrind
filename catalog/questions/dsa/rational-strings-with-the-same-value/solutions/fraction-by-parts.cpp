#include <numeric>
#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    bool isRationalEqual(string s, string t) {
        return valueOf(s) == valueOf(t);
    }

private:
    static long long powerOfTen(int e) {
        long long p = 1;
        for (int i = 0; i < e; i++) {
            p *= 10;
        }
        return p;
    }

    static pair<long long, long long> valueOf(const string& text) {
        string head = text, repeating;
        size_t open = text.find('(');
        if (open != string::npos) {
            head = text.substr(0, open);
            repeating = text.substr(open + 1, text.size() - open - 2);
        }
        string whole = head, digits;
        size_t dot = head.find('.');
        if (dot != string::npos) {
            whole = head.substr(0, dot);
            digits = head.substr(dot + 1);
        }
        long long a = (long long)digits.size(), b = (long long)repeating.size();
        long long head10 = stoll(whole + digits);
        long long num, den;
        if (b == 0) {
            num = head10;
            den = powerOfTen((int)a);
        } else {
            long long nines = powerOfTen((int)b) - 1;
            den = powerOfTen((int)a) * nines;
            num = head10 * nines + stoll(repeating);
        }
        long long g = gcd(num, den);
        return make_pair(num / g, den / g);
    }
};
