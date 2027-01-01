#include <initializer_list>
#include <vector>
using namespace std;

class Solution {
public:
    int countPrimeDigitMultiples(int a, int b, int k) {
        vector<bool> prime(91, false);
        for (int p : {2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89}) prime[p] = true;
        long long first = ((long long)a + k - 1) / k * k;  // the first multiple of k at or above a
        int total = 0;
        for (long long n = first; n <= b; n += k) {
            int digitSum = 0;
            long long rest = n;
            while (rest > 0) {
                digitSum += rest % 10;
                rest /= 10;
            }
            if (prime[digitSum]) total++;
        }
        return total;
    }
};
