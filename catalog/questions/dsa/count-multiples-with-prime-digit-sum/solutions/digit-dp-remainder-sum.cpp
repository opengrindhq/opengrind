#include <initializer_list>
#include <string>
#include <vector>
using namespace std;

class Solution {
    int k;
    vector<long long> memo;
    vector<bool> prime;

    long long ways(int left, int rem, int s) {
        if (left == 0) return (rem == 0 && prime[s]) ? 1 : 0;
        long long& slot = memo[((long long)left * k + rem) * 91 + s];
        if (slot >= 0) return slot;
        long long total = 0;
        for (int d = 0; d <= 9; d++) total += ways(left - 1, (rem * 10 + d) % k, s + d);
        slot = total;
        return total;
    }

    long long upto(int x) {
        string digits = to_string(x);
        int n = digits.size();
        long long total = 0;
        int rem = 0, s = 0;
        for (int i = 0; i < n; i++) {
            int c = digits[i] - '0';
            for (int d = 0; d < c; d++) total += ways(n - i - 1, (rem * 10 + d) % k, s + d);
            rem = (rem * 10 + c) % k;
            s += c;
        }
        if (rem == 0 && prime[s]) total++;
        return total;
    }

public:
    int countPrimeDigitMultiples(int a, int b, int k) {
        this->k = k;
        prime.assign(91, false);
        for (int p : {2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89}) prime[p] = true;
        memo.assign(11 * k * 91, -1);
        return (int)(upto(b) - upto(a - 1));
    }
};
