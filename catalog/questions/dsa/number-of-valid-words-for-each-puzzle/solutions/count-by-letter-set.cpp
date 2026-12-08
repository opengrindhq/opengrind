#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findNumOfValidWords(vector<string>& words, vector<string>& puzzles) {
        unordered_map<int, int> counts;
        for (const string& word : words) {
            counts[letterMask(word)]++;
        }
        vector<int> answer;
        for (const string& puzzle : puzzles) {
            int first = 1 << (puzzle[0] - 'a');
            int rest = letterMask(puzzle.substr(1));
            int total = 0;
            int sub = rest;
            while (true) {
                auto found = counts.find(sub | first);
                if (found != counts.end()) total += found->second;
                if (sub == 0) break;
                sub = (sub - 1) & rest;
            }
            answer.push_back(total);
        }
        return answer;
    }

private:
    int letterMask(const string& text) {
        int mask = 0;
        for (char ch : text) mask |= 1 << (ch - 'a');
        return mask;
    }
};
