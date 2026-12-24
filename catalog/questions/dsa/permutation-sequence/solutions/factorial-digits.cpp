#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string getPermutation(int n, int k) {
        vector<int> fact(n + 1, 1);
        vector<int> digits; // digits not used yet, in order
        for (int i = 1; i <= n; i++) {
            fact[i] = fact[i - 1] * i;
            digits.push_back(i);
        }
        int skip = k - 1; // arrangements that come before the answer
        string out;
        for (int size = n; size >= 1; size--) {
            int block = fact[size - 1]; // arrangements behind each choice of digit
            int index = skip / block; // whole blocks to pass
            skip %= block;
            int digit = digits[index];
            digits.erase(digits.begin() + index);
            out += to_string(digit);
        }
        return out;
    }
};
