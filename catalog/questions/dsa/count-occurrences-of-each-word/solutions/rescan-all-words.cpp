#include <algorithm>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> countWords(string s) {
        vector<string> words;
        istringstream in(s);
        string piece;
        while (in >> piece) {
            words.push_back(piece);
        }
        vector<string> answer;
        for (int i = 0; i < (int)words.size(); i++) {
            const string& word = words[i];
            int count = 0;
            for (const string& other : words) {
                if (other == word) {
                    count++;
                }
            }
            if (find(words.begin(), words.end(), word) - words.begin() == i) {
                answer.push_back(word + " " + to_string(count));
            }
        }
        return answer;
    }
};
