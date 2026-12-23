class Solution {
public:
    void reverseString(vector<char>& s) {
        int left = 0, right = (int)s.size() - 1;
        while (left < right) {
            char first = s[left], last = s[right];
            s[left] = last;
            s[right] = first;
            left++;
            right--;
        }
    }
};
