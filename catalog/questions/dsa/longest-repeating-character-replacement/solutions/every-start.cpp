class Solution {
public:
    int characterReplacement(string s, int k) {
        int n = (int)s.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            vector<int> count(26, 0);
            int top = 0;
            for (int end = start; end < n; end++) {
                int c = s[end] - 'A';
                count[c]++;
                top = max(top, count[c]);
                int size = end - start + 1;
                int changes = size - top;  // letters to change so the piece is one letter
                if (changes > k) {
                    break;
                }
                best = max(best, size);
            }
        }
        return best;
    }
};
