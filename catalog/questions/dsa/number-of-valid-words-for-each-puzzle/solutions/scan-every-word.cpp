#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findNumOfValidWords(vector<string>& words, vector<string>& puzzles) {
        vector<int> answer;
        for (const string& puzzle : puzzles) {
            char first = puzzle[0];
            set<char> allowed(puzzle.begin(), puzzle.end());
            int count = 0;
            for (const string& word : words) {
                set<char> letters(word.begin(), word.end());
                set<char> extra;
                for (char ch : letters) {
                    if (!allowed.count(ch)) extra.insert(ch);
                }
                bool hasFirst = letters.count(first) > 0;
                if (hasFirst && extra.empty()) count++;
            }
            answer.push_back(count);
        }
        return answer;
    }
};
