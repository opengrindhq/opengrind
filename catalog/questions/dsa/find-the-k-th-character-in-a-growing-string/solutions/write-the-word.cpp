#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    char kthCharacter(long long k, vector<int>& operations) {
        string word = "a";
        for (int operation : operations) {
            string copy = "";
            for (char letter : word) {
                if (operation == 1) letter = letter == 'z' ? 'a' : (char)(letter + 1);
                copy += letter;
            }
            word += copy;  // the word is now twice as long
        }
        return word[k - 1];
    }
};
