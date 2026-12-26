class Solution {
public:
    char findKthBit(int n, int k) {
        string text = "0";
        for (int round = 1; round < n; round++) {
            string right_half;
            for (int i = (int)text.size() - 1; i >= 0; i--) {
                right_half += text[i] == '0' ? '1' : '0';
            }
            text = text + "1" + right_half;
        }
        return text[k - 1];
    }
};
