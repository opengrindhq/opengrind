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
        int m = a.size();
        int front = 0;
        while (front < m && a[front] == b[front]) front++;
        int back = 0;
        while (back < m - front && a[m - 1 - back] == b[b.size() - 1 - back]) back++;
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
