#include <string>
using namespace std;

class Solution {
public:
    string stringHash(string s, int k) {
        string result;
        for (int block = 0; block < (int)s.size() / k; block++) {
            int total = 0;
            for (int i = 0; i < (int)s.size(); i++) {
                if (i / k == block) {
                    int value = s[i] - 'a';
                    total += value;
                }
            }
            int rest = total % 26;
            char letter = 'a' + rest;
            result += letter;
        }
        return result;
    }
};
