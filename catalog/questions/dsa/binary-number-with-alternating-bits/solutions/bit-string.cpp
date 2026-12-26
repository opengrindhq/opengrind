class Solution {
public:
    bool hasAlternatingBits(int n) {
        string text;  // the bits of n, highest first
        for (int rest = n; rest > 0; rest /= 2) {
            text.insert(text.begin(), rest % 2 == 1 ? '1' : '0');
        }
        for (int i = 1; i < (int)text.size(); i++) {
            char left = text[i - 1];
            char right = text[i];
            bool differs = left != right;
            if (!differs) return false;
        }
        return true;
    }
};
