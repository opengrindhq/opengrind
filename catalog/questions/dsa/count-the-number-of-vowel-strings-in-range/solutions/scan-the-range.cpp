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
            if (isVowel(word.front()) && isVowel(word.back())) {
                count++;
            }
        }
        return count;
    }
};
