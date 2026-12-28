#include <string>
using namespace std;

class Solution {
public:
    string smallestStable(string digits, int k) {
        int n = digits.size();
        // The answer can't start with 0, so the smallest prefix is a 1 followed by zeros.
        // An ordinary integer holds a prefix of up to 18 digits. Longer ones take far too long to try anyway.
        unsigned long long prefix = 1;
        for (int i = 1; i < k; i++) prefix *= 10;
        while (true) {
            string text = to_string(prefix);
            string repeated;
            while ((int)repeated.size() < n) repeated += text;
            repeated.resize(n);
            if (repeated >= digits) return repeated;
            prefix++;
        }
    }
};
