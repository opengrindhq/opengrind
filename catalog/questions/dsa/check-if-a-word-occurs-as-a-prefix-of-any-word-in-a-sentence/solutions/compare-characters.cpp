#include <string>
using namespace std;

class Solution {
public:
    int isPrefixOfWord(string sentence, string searchWord) {
        int length = sentence.size();
        int m = searchWord.size();
        int number = 1;
        int start = 0;
        while (start < length) {
            size_t space = sentence.find(' ', start);
            int end = space == string::npos ? length : (int) space;
            // The word must be long enough, and each of its first letters must agree with the search word.
            if (end - start >= m) {
                int k = 0;
                while (k < m && sentence[start + k] == searchWord[k]) {
                    k++;
                }
                if (k == m) {
                    return number;
                }
            }
            number++;
            start = end + 1;
        }
        return -1;
    }
};
