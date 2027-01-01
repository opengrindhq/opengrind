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
        string turned = core;
        int moved = 0;
        while (moved < (int)turned.size() && string("aeiou").find((char)tolower((unsigned char)turned[0])) == string::npos) {
            turned = turned.substr(1) + turned[0];
            moved++;
        }
        string suffix = moved == 0 ? "way" : "ay";
        string answer = word.substr(0, start) + turned + suffix + word.substr(end);
        return answer;
    }
};
