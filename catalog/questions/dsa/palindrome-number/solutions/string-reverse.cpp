class Solution {
public:
    bool isPalindrome(int x) {
        string text = to_string(x);
        string backwards(text.rbegin(), text.rend());
        return text == backwards;
    }
};
