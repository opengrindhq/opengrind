#include <string>
using namespace std;

class Solution {
public:
    string primeIndexChars(string text) {
        int n = text.size();
        string out;
        for (int i = 2; i < n; i++) {
            int d = 2;
            while (d * d <= i && i % d != 0) d++;
            // The loop passed the square root of i without finding a divisor.
            bool prime = d * d > i;
            if (prime) out += text[i];
        }
        return out;
    }
};
