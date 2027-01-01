#include <string>
using namespace std;

class Solution {
public:
    char kthCharacter(int k) {
        string word = "a";
        while ((int)word.size() < k) {
            int size = word.size();
            for (int i = 0; i < size; i++) {
                int shift = (word[i] - 'a' + 1) % 26;  // z wraps around to a
                word += (char)('a' + shift);
            }
        }
        return word[k - 1];
    }
};
