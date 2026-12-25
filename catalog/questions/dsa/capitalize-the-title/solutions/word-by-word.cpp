#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string capitalizeTitle(string title) {
        string fixed;
        size_t start = 0;
        while (start < title.size()) {
            // The word runs from start up to the next space, or to the end of the title.
            size_t end = title.find(' ', start);
            if (end == string::npos) end = title.size();
            size_t length = end - start;
            string changed;
            for (size_t k = start; k < end; k++) {
                bool upper = length > 2 && k == start;
                char c = upper ? toupper(title[k]) : tolower(title[k]);
                changed += c;
            }
            fixed += changed;
            if (end < title.size()) fixed += ' ';
            start = end + 1;
        }
        return fixed;
    }
};
