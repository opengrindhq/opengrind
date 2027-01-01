#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int possibleStringCount(string word) {
        vector<string> texts = {word};  // no mistake at all
        size_t start = 0;
        while (start < word.size()) {
            size_t end = start;
            while (end < word.size() && word[end] == word[start]) end++;
            string run = word.substr(start, end - start);
            size_t shorter = run.size() - 1;  // at least one letter of the run was meant
            for (size_t cut = 1; cut <= shorter; cut++) {
                texts.push_back(word.substr(0, start) + word.substr(start + cut));
            }
            start = end;
        }
        return (int)texts.size();
    }
};
