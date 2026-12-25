#include <string>
using namespace std;

class Solution {
public:
    string reversePrefix(string word, char ch) {
        // The part to reverse ends at the first ch. -1 means none was found.
        int end = -1;
        for (int i = 0; i < (int)word.size(); i++) {
            char letter = word[i];
            if (letter == ch) {
                end = i;
                break;
            }
        }
        if (end == -1) {
            return word;
        }

        string letters = word;
        int left = 0, right = end;
        while (left < right) {
            char first = letters[left], last = letters[right];
            letters[left] = last;
            letters[right] = first;
            left++;
            right--;
        }
        return letters;
    }
};
