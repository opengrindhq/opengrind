#include <string>
using namespace std;

class Solution {
public:
    long long distinctAfterZeroRemoval(long long n) {
        string digits = to_string(n);
        int k = digits.size();
        long long total = 0;
        for (int d = 1; d < k; d++) total += power9(d);
        for (int i = 0; i < k; i++) {
            int c = digits[i] - '0';
            if (c == 0) return total;
            total += (long long)(c - 1) * power9(k - i - 1);
        }
        return total + 1;
    }
private:
    long long power9(int e) {
        long long p = 1;
        for (int j = 0; j < e; j++) p *= 9;
        return p;
    }
};
