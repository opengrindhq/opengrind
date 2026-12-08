#include <array>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string replaceWords(vector<string>& dictionary, string sentence) {
        vector<array<int, 26>> child(1);
        child[0].fill(-1);
        vector<bool> rootEnd(1, false);
        for (const string& root : dictionary) {
            int node = 0;
            for (char ch : root) {
                int idx = ch - 'a';
                if (child[node][idx] == -1) {
                    child[node][idx] = (int)child.size();
                    array<int, 26> blank;
                    blank.fill(-1);
                    child.push_back(blank);
                    rootEnd.push_back(false);
                }
                node = child[node][idx];
            }
            rootEnd[node] = true;
        }

        string result;
        stringstream in(sentence);
        string word;
        bool first = true;
        while (getline(in, word, ' ')) {
            string replacement = word;
            int node = 0;
            for (size_t i = 0; i < word.size(); i++) {
                int next = child[node][word[i] - 'a'];
                if (next == -1) break;
                node = next;
                if (rootEnd[node]) {
                    replacement = word.substr(0, i + 1);
                    break;
                }
            }
            if (!first) result += ' ';
            result += replacement;
            first = false;
        }
        return result;
    }
};
