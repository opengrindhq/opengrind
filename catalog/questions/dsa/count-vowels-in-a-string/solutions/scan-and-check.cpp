#include <string>
using namespace std;

class Solution {
public:
    int countVowels(string s) {
        const string vowels = "aeiouAEIOU";
        int count = 0;
        for (char ch : s) {
            if (vowels.find(ch) != string::npos) count++;
        }
        return count;
    }
};
