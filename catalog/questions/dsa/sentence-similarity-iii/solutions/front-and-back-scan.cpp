#include <sstream>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool areSentencesSimilar(string sentence1, string sentence2) {
        vector<string> a = words(sentence1);
        vector<string> b = words(sentence2);
        if (a.size() > b.size()) swap(a, b);
        // a is the shorter list. Match its words from the start, then the rest of them from the end.
        int m = a.size(), n = b.size();
        int front = 0, back = 0;
        while (front < m) {
            const string &x = a[front], &y = b[front];
            if (x != y) break;
            front++;
        }
        int rest = m - front;  // the words the end still has to match, so none is counted twice
        while (back < rest) {
            int i = m - 1 - back, j = n - 1 - back;
            const string &x = a[i], &y = b[j];
            if (x != y) break;
            back++;
        }
        return front + back == m;
    }

private:
    vector<string> words(const string& s) {
        vector<string> out;
        istringstream in(s);
        string w;
        while (in >> w) out.push_back(w);
        return out;
    }
};
