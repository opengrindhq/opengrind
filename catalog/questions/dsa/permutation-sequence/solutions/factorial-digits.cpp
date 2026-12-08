#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string getPermutation(int n, int k) {
        vector<int> fact(n + 1, 1);
        for (int i = 1; i <= n; i++) {
            fact[i] = fact[i - 1] * i;
        }
        vector<int> digits;
        for (int i = 1; i <= n; i++) {
            digits.push_back(i);
        }
        string out;
        k--;
        for (int size = n; size >= 1; size--) {
            int index = k / fact[size - 1];
            k %= fact[size - 1];
            out += to_string(digits[index]);
            digits.erase(digits.begin() + index);
        }
        return out;
    }
};
