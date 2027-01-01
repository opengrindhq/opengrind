#include <string>
using namespace std;

class Solution {
public:
    bool isPrime(long long x) {
        if (x < 2) return false;
        if (x % 2 == 0) return x == 2;
        for (long long d = 3; d * d <= x; d += 2) {
            if (x % d == 0) return false;
        }
        return true;
    }

    int countPrimeSplits(string s) {
        return countFrom(s, 0);
    }

private:
    // The ways to cut the digits from position i to the end.
    int countFrom(const string& s, int i) {
        int n = s.size();
        if (i == n) {
            return 1;  // nothing is left: the cut is finished, which is one way
        }
        if (s[i] == '0') {
            return 0;  // no piece starts with 0
        }
        int total = 0;
        for (int end = i + 1; end <= n; end++) {
            string piece = s.substr(i, end - i);  // a first piece to try
            if (isPrime(stoll(piece))) {
                int found = countFrom(s, end);  // the ways to cut what is left
                int before = total;  // the ways that start with a shorter piece
                total = before + found;
            }
        }
        return total;
    }
};
