#include <string>
using namespace std;

class Solution {
public:
    bool isSumEqual(string firstWord, string secondWord, string targetWord) {
        const string* words[] = {&firstWord, &secondWord, &targetWord};
        long long numbers[] = {0, 0, 0};  // the number each word makes
        for (int w = 0; w < 3; w++) {
            const string& word = *words[w];
            long long number = 0;
            for (int i = 0; i < (int)word.size(); i++) {
                int digit = word[i] - 'a';  // a is 0, j is 9
                int right = (int)word.size() - 1 - i;  // letters to its right
                long long place = 1;
                for (int k = 0; k < right; k++) {
                    place *= 10;
                }
                long long part = digit * place;
                number += part;
            }
            numbers[w] = number;
        }
        long long total = numbers[0] + numbers[1];
        return total == numbers[2];
    }
};
