#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class BrowserHistory {
    string current;
    // The nearest page is on top of each stack.
    vector<string> behind;
    vector<string> ahead;

public:
    BrowserHistory(string homepage) : current(homepage) {}

    void visit(string url) {
        behind.push_back(current);
        current = url;
        ahead.clear();
    }

    string back(int steps) {
        int moves = min(steps, (int)behind.size());
        for (int i = 0; i < moves; i++) {
            ahead.push_back(current);
            current = behind.back();
            behind.pop_back();
        }
        return current;
    }

    string forward(int steps) {
        int moves = min(steps, (int)ahead.size());
        for (int i = 0; i < moves; i++) {
            behind.push_back(current);
            current = ahead.back();
            ahead.pop_back();
        }
        return current;
    }
};
