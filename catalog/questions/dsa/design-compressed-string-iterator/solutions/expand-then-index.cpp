#include <cctype>
#include <string>
using namespace std;

class StringIterator {
    string text;
    size_t pos = 0;

public:
    StringIterator(string compressedString) {
        size_t i = 0, n = compressedString.size();
        while (i < n) {
            char letter = compressedString[i++];
            long long count = 0;
            while (i < n && isdigit((unsigned char)compressedString[i])) {
                count = count * 10 + (compressedString[i++] - '0');
            }
            text.append(count, letter);
        }
    }

    char next() {
        if (pos == text.size()) return ' ';
        pos++;
        return text[pos - 1];
    }

    bool hasNext() {
        return pos < text.size();
    }
};
