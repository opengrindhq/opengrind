#include <string>
using namespace std;

class SplitIterator {
public:
    SplitIterator(string text, char delimiter) : text(text), delimiter(delimiter), pos(0), finished(false) {}

    bool hasNext() {
        return !finished;
    }

    string next() {
        size_t end = text.find(delimiter, pos);
        if (end == string::npos) {
            finished = true;
            return text.substr(pos);
        }
        string piece = text.substr(pos, end - pos);
        pos = end + 1;
        return piece;
    }

private:
    string text;
    char delimiter;
    size_t pos;
    bool finished;
};
