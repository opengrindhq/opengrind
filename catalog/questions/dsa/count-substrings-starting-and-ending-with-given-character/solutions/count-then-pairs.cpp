#include <string>
using namespace std;

class Solution {
public:
    long long countSubstrings(string s, char c) {
        long long k = 0;
        for (char ch : s) {
            if (ch == c) k++;
        }
        return k * (k + 1) / 2;
    }
};
