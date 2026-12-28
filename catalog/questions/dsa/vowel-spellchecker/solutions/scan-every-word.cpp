#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> spellchecker(vector<string>& wordlist, vector<string>& queries) {
        int n = wordlist.size();
        vector<string> answer;
        for (const string& query : queries) {
            string pick = "";
            for (int i = 0; i < n; i++) {
                if (wordlist[i] == query) {
                    pick = wordlist[i];
                    break;
                }
            }
            if (pick == "") {
                for (int j = 0; j < n; j++) {
                    if (lowerOf(wordlist[j]) == lowerOf(query)) {
                        pick = wordlist[j];
                        break;
                    }
                }
            }
            if (pick == "") {
                for (int k = 0; k < n; k++) {
                    if (shapeOf(wordlist[k]) == shapeOf(query)) {
                        pick = wordlist[k];
                        break;
                    }
                }
            }
            answer.push_back(pick);
        }
        return answer;
    }

private:
    string lowerOf(string word) {
        for (char& c : word) c = tolower(c);
        return word;
    }

    string shapeOf(const string& word) {
        string shape = lowerOf(word);
        for (char& c : shape) {
            if (string("aeiou").find(c) != string::npos) c = '*';
        }
        return shape;
    }
};
