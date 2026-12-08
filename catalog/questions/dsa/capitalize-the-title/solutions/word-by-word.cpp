#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string capitalizeTitle(string title) {
        string result;
        size_t start = 0;
        while (start < title.size()) {
            size_t end = title.find(' ', start);
            if (end == string::npos) end = title.size();
            size_t length = end - start;
            for (size_t k = start; k < end; k++) {
                bool upper = length > 2 && k == start;
                char c = upper ? toupper(title[k]) : tolower(title[k]);
                result += c;
            }
            if (end < title.size()) result += ' ';
            start = end + 1;
        }
        return result;
    }
};
