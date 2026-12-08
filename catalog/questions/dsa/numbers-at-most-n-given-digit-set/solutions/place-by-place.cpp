#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int atMostNGivenDigitSet(vector<string>& digits, int n) {
        string s = to_string(n);
        int len = (int)s.size();
        long long m = (long long)digits.size();
        long long total = 0;
        for (int length = 1; length < len; length++) {
            long long p = 1;
            for (int j = 0; j < length; j++) p *= m;
            total += p;
        }
        for (int i = 0; i < len; i++) {
            char ch = s[i];
            long long smaller = 0;
            bool found = false;
            for (const string& d : digits) {
                if (d[0] < ch) smaller++;
                if (d[0] == ch) found = true;
            }
            long long p = 1;
            for (int j = 0; j < len - i - 1; j++) p *= m;
            total += smaller * p;
            if (!found) return (int)total;
        }
        return (int)total + 1;
    }
};
