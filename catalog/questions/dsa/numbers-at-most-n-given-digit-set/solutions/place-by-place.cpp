#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int atMostNGivenDigitSet(vector<string>& digits, int n) {
        string s = to_string(n);
        int len = (int)s.size();
        int m = (int)digits.size();
        // Every number with fewer digits than n is free to use any digit at every place.
        long long shorter = 0;
        for (int length = 1; length < len; length++) {
            shorter += power(m, length);
        }
        long long total = shorter;
        for (int i = 0; i < len; i++) {
            // Every place before this one matches n. A smaller digit here leaves every later place free.
            char ch = s[i];
            long long smaller = 0;
            bool found = false;
            for (const string& d : digits) {
                if (d[0] < ch) smaller++;
                if (d[0] == ch) found = true;
            }
            long long free = power(m, len - i - 1);
            long long added = smaller * free;
            total += added;
            if (!found) return (int)total;
        }
        // Every digit of n is in the list, so n itself can be written.
        total += 1;
        return (int)total;
    }

private:
    long long power(long long base, int exp) {
        long long result = 1;
        for (int j = 0; j < exp; j++) result *= base;
        return result;
    }
};
