#include <string>
using namespace std;

class Solution {
public:
    int countVowels(string s) {
        int count = 0;
        for (char c : s) {
            if (string("aeiouAEIOU").find(c) != string::npos) count++;
        }
        return count;
    }
};
