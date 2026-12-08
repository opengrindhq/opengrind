#include <string>
using namespace std;

class Solution {
public:
    bool isSumEqual(string firstWord, string secondWord, string targetWord) {
        return value(firstWord) + value(secondWord) == value(targetWord);
    }

    long long value(const string& word) {
        long long number = 0;
        for (char letter : word) {
            number = number * 10 + (letter - 'a');
        }
        return number;
    }
};
