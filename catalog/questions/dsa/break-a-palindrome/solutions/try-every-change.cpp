#include <string>
using namespace std;

class Solution {
public:
    string breakPalindrome(string palindrome) {
        int n = palindrome.size();
        if (n == 1) return "";
        string best = "";
        for (int i = 0; i < n; i++) {
            // The smallest valid word that a change at position i can give. Empty means none yet.
            string here = "";
            for (char letter = 'a'; letter <= 'z'; letter++) {
                if (letter == palindrome[i]) continue;
                string candidate = palindrome;
                candidate[i] = letter;
                if (!isPalindrome(candidate) && (here.empty() || candidate < here)) here = candidate;
            }
            if (!here.empty() && (best.empty() || here < best)) best = here;
        }
        return best;
    }

private:
    bool isPalindrome(const string& text) {
        return text == string(text.rbegin(), text.rend());
    }
};
