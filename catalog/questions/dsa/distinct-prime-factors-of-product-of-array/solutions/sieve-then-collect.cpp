#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctPrimeFactors(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        // smallest[v] starts as v and becomes the smallest prime factor once a prime marks it.
        vector<int> smallest(top + 1);
        for (int v = 0; v <= top; v++) smallest[v] = v;
        for (int p = 2; p * p <= top; p++) {
            if (smallest[p] == p) {
                for (int m = p * p; m <= top; m += p) {
                    if (smallest[m] == m) smallest[m] = p;
                }
            }
        }
        set<int> primes;
        for (int value : nums) {
            int left = value;
            while (left > 1) {
                int number = left;
                int prime = smallest[number];
                primes.insert(prime);
                while (left % prime == 0) left /= prime;
            }
        }
        return (int)primes.size();
    }
};
