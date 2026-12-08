#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class TextEditor {
    // Letters before the cursor and after it, each with the nearest letter at the back.
    vector<char> left, right;

    string recent() {
        int from = max(0, (int)left.size() - 10);
        return string(left.begin() + from, left.end());
    }

public:
    TextEditor() {}

    void addText(string text) {
        for (char c : text) left.push_back(c);
    }

    int deleteText(int k) {
        int count = min(k, (int)left.size());
        left.resize(left.size() - count);
        return count;
    }

    string cursorLeft(int k) {
        for (int i = 0; i < k && !left.empty(); i++) {
            right.push_back(left.back());
            left.pop_back();
        }
        return recent();
    }

    string cursorRight(int k) {
        for (int i = 0; i < k && !right.empty(); i++) {
            left.push_back(right.back());
            right.pop_back();
        }
        return recent();
    }
};
