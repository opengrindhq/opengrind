#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string kthLuckyNumber(int k) {
        long long m = (long long)k + 1;
        string out;
        while (m > 1) {
            out += (m & 1) ? '7' : '4';
            m >>= 1;
        }
        reverse(out.begin(), out.end());
        return out;
    }
};
