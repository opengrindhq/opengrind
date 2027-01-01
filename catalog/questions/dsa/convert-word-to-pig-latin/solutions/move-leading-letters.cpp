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
        while (i < (int)core.size()) {
            char letter = core[i];
            if (string("aeiou").find((char)tolower((unsigned char)letter)) != string::npos) break;
            i++;
        }
        string suffix = i == 0 ? "way" : "ay";
        string front = core.substr(0, i);
        string rest = core.substr(i);
        string answer = word.substr(0, start) + rest + front + suffix + word.substr(end);
        return answer;
    }
};
