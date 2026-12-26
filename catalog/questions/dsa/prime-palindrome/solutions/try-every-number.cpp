#include <string>
using namespace std;

class Solution {
public:
    int primePalindrome(int n) {
        int m = n;
        while (true) {
            string text = to_string(m);
            if (isPrime(m) && text == string(text.rbegin(), text.rend())) {
                return m;
            }
            m++;
        }
    }

private:
    bool isPrime(int x) {
        if (x < 2) {
            return false;
        }
        for (int d = 2; d < x; d++) {
            if (x % d == 0) {
                return false;
            }
        }
        return true;
    }
};
