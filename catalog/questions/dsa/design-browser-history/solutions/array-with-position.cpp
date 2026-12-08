#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class BrowserHistory {
    vector<string> pages;
    int pos;

public:
    BrowserHistory(string homepage) : pos(0) {
        pages.push_back(homepage);
    }

    void visit(string url) {
        // Cut off the pages ahead of the current one, then add the new page after it.
        pages.resize(pos + 1);
        pages.push_back(url);
        pos++;
    }

    string back(int steps) {
        pos = max(0, pos - steps);
        return pages[pos];
    }

    string forward(int steps) {
        pos = min((int)pages.size() - 1, pos + steps);
        return pages[pos];
    }
};
