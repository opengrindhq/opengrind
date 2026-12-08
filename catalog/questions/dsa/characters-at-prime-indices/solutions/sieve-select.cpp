#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string primeIndexChars(string text) {
        int n = text.size();
        vector<bool> isPrime(n, false);
        for (int i = 2; i < n; i++) isPrime[i] = true;
        for (int i = 2; i < n; i++) {
            if (isPrime[i]) {
                for (int j = i * i; j < n; j += i) isPrime[j] = false;
            }
        }
        string out;
        for (int i = 0; i < n; i++) {
            if (isPrime[i]) out += text[i];
        }
        return out;
    }
};
