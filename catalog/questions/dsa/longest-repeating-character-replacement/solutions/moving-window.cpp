class Solution {
public:
    int characterReplacement(string s, int k) {
        vector<int> count(26, 0);
        int left = 0;
        int top = 0;  // the best letter count seen in any window so far
        for (int right = 0; right < (int)s.size(); right++) {
            top = max(top, ++count[s[right] - 'A']);
            if (right - left + 1 - top > k) {
                count[s[left] - 'A']--;
                left++;
            }
        }
        return (int)s.size() - left;
    }
};
