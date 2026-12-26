class Solution {
    public String reverseOnlyLetters(String s) {
        char[] chars = s.toCharArray();
        int left = 0, right = chars.length - 1;
        while (left < right) {
            char first = chars[left], last = chars[right];
            if (!Character.isLetter(first)) {
                left++;
            } else if (!Character.isLetter(last)) {
                right--;
            } else {
                chars[left] = last;
                chars[right] = first;
                left++;
                right--;
            }
        }
        return new String(chars);
    }
}
