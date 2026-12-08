#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string convertWord(string word) {
        int start = 0;
        while (start < (int)word.size() && !isalpha((unsigned char)word[start])) start++;
        int end = (int)word.size();
        while (end > start && !isalpha((unsigned char)word[end - 1])) end--;
        string core = word.substr(start, end - start);
        int i = 0;
        while (i < (int)core.size() && string("aeiou").find((char)tolower((unsigned char)core[i])) == string::npos) i++;
        string suffix = i == 0 ? "way" : "ay";
        return word.substr(0, start) + core.substr(i) + core.substr(0, i) + suffix + word.substr(end);
    }
};
