#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    int nonSpecialCount(int l, int r) {
        int root = (int)sqrt((double)r);
        while ((long long)root * root > r) root--;
        while ((long long)(root + 1) * (root + 1) <= r) root++;
        vector<bool> isPrime(root + 1, true);
        isPrime[0] = false;
        isPrime[1] = false;
        for (int p = 2; (long long)p * p <= root; p++) {
            if (isPrime[p]) {
                for (int m = p * p; m <= root; m += p) {
                    isPrime[m] = false;
                }
            }
        }
        int special = 0;
        for (int p = 2; p <= root; p++) {
            if (isPrime[p] && (long long)p * p >= l) {
                special++;
            }
        }
        return (r - l + 1) - special;
    }
};
