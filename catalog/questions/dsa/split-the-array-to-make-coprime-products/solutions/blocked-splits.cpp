#include <vector>
using namespace std;

class Solution {
public:
    int findValidSplit(vector<int>& nums) {
        int n = nums.size();
        vector<int> primes;
        for (int p = 2; p <= 1000; p++) {
            bool isPrime = true;
            for (int q = 2; q * q <= p; q++) {
                if (p % q == 0) {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime) primes.push_back(p);
        }
        vector<int> first(1000001, -1), last(1000001, -1);
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            for (int p : primes) {
                if (p * p > x) break;
                if (x % p == 0) {
                    if (first[p] < 0) first[p] = i;
                    last[p] = i;
                    while (x % p == 0) x /= p;
                }
            }
            if (x > 1) {
                if (first[x] < 0) first[x] = i;
                last[x] = i;
            }
        }
        // A prime blocks the cuts from its first position up to, but not including, its last position.
        vector<int> diff(n + 1, 0);
        for (int p = 2; p <= 1000000; p++) {
            if (first[p] >= 0 && first[p] < last[p]) {
                diff[first[p]]++;
                diff[last[p]]--;
            }
        }
        int blocked = 0;
        for (int i = 0; i < n - 1; i++) {
            blocked += diff[i];
            if (blocked == 0) return i;
        }
        return -1;
    }
};
