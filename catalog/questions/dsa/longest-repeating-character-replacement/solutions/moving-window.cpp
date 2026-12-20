class Solution {
public:
    int characterReplacement(string s, int k) {
        vector<int> count(26, 0);
        int left = 0;
        int top = 0;  // the most times one letter has filled the window so far
        for (int right = 0; right < (int)s.size(); right++) {
            int c = s[right] - 'A';
            count[c]++;
            top = max(top, count[c]);
            int size = right - left + 1;  // the window with the new letter in it
            int changes = size - top;  // letters to change so the window is one letter
            if (changes > k) {
                count[s[left] - 'A']--;
                left++;
            }
            int length = right - left + 1;  // the window kept: the longest fit found so far
            (void)length;
        }
        return (int)s.size() - left;
    }
};
