#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int vowelStrings(vector<string>& words, int left, int right) {
        auto isVowel = [](char c) {
            return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
        };
        int count = 0;
        for (int i = left; i <= right; i++) {
            const string& word = words[i];
            // A one-letter word gives the same letter twice.
            char first = word.front();
            char last = word.back();
            if (isVowel(first) && isVowel(last)) {
                count++;
            }
        }
        return count;
    }
};
