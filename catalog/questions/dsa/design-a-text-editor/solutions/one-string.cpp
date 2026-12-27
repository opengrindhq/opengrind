#include <algorithm>
#include <string>
using namespace std;

class TextEditor {
    string text;
    int cursor = 0;  // how many letters are before the cursor

    string recent() {
        int from = max(0, cursor - 10);
        return text.substr(from, cursor - from);
    }

public:
    TextEditor() {}

    void addText(string text) {
        string before = this->text.substr(0, cursor);
        string after = this->text.substr(cursor);
        this->text = before + text + after;
        int end = cursor + (int)text.size();  // where the new letters stop
        cursor = end;
    }

    int deleteText(int k) {
        int count = min(k, cursor);
        string before = text.substr(0, cursor - count);
        string after = text.substr(cursor);
        text = before + after;
        cursor -= count;
        return count;
    }

    string cursorLeft(int k) {
        cursor = max(0, cursor - k);
        return recent();
    }

    string cursorRight(int k) {
        cursor = min((int)text.size(), cursor + k);
        return recent();
    }
};
