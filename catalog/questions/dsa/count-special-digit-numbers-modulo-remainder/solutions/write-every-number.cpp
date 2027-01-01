#include <vector>
using namespace std;

class Solution {
    // The digits position k may take, counting positions from 1.
    vector<int> digitsAt(int k) {
        if (k == 1) return {1, 4, 6, 8, 9};
        for (int i = 2; i < k; i++)
            if (k % i == 0) return {0, 1, 4, 6, 8, 9};
        return {2, 3, 5, 7};
    }

public:
    int countSpecialDigitNumbers(int d, int e, int f) {
        const int MOD = 1000000007;
        // Write every allowed prefix of d - 1 digits. Before any digit there is one, the empty prefix.
        vector<long long> prefixes = {0};
        for (int k = 1; k < d; k++) {
            vector<long long> longer;
            for (long long prefix : prefixes)
                for (int digit : digitsAt(k)) longer.push_back(prefix * 10 + digit);
            prefixes = longer;
        }
        // Finish each prefix with every digit the last position may take.
        vector<int> lastDigits = digitsAt(d);
        vector<int> remainders;
        int count = 0;
        for (long long prefix : prefixes) {
            for (int digit : lastDigits) {
                long long number = prefix * 10 + digit;
                remainders.push_back((int)(number % e));
                if (number % e == f) count++;
            }
        }
        return count % MOD;
    }
};
