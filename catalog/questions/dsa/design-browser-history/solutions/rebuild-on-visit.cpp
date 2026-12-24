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
        // Copy the pages up to the current one, then add the new page after them.
        vector<string> kept(pages.begin(), pages.begin() + pos + 1);
        kept.push_back(url);
        pages = kept;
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
