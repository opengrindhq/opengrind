#include <string>
using namespace std;

class Solution {
public:
    bool isSumEqual(string firstWord, string secondWord, string targetWord) {
        const string* words[] = {&firstWord, &secondWord, &targetWord};
        long long numbers[] = {0, 0, 0};  // the number each word makes
        for (int w = 0; w < 3; w++) {
            long long number = 0;
            for (char letter : *words[w]) {
                int digit = letter - 'a';  // a is 0, j is 9
                long long shifted = number * 10;  // move the digits so far one place left
                number = shifted + digit;
            }
            numbers[w] = number;
        }
        long long total = numbers[0] + numbers[1];
        return total == numbers[2];
    }
};
