class Solution {
    public void reverseString(char[] s) {
        int left = 0, right = s.length - 1;
        while (left < right) {
            char first = s[left], last = s[right];
            s[left] = last;
            s[right] = first;
            left++;
            right--;
        }
    }
}
