#include <string>
#include <vector>
using namespace std;

class Solution {
    vector<string> found;  // every valid string, in alphabetical order

    void extend(const string& text, int n) {
        if ((int)text.size() == n) {
            found.push_back(text);
            return;
        }
        for (char letter : string("abc")) {
            if (text.empty() || text.back() != letter) {  // never the same letter twice in a row
                extend(text + letter, n);
            }
        }
    }

public:
    string getHappyString(int n, int k) {
        extend("", n);
        return k <= (int)found.size() ? found[k - 1] : "";
    }
};
