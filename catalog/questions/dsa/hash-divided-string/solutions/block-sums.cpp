#include <string>
using namespace std;

class Solution {
public:
    string stringHash(string s, int k) {
        string result;
        for (int start = 0; start < (int)s.size(); start += k) {
            int total = 0;
            for (int i = start; i < start + k; i++) {
                int value = s[i] - 'a';
                total += value;
            }
            int rest = total % 26;
            char letter = 'a' + rest;
            result += letter;
        }
        return result;
    }
};
