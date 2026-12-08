#include <string>
using namespace std;

class Solution {
public:
    int getLucky(string s, int k) {
        string digits;
        for (char c : s) digits += to_string(c - 'a' + 1);
        int total = 0;
        for (char d : digits) total += d - '0';
        for (int pass = 1; pass < k; pass++) {
            int next = 0;
            for (int v = total; v > 0; v /= 10) next += v % 10;
            total = next;
        }
        return total;
    }
};
