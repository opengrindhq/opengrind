class Solution {
    public int lengthOfLastWord(String s) {
        int end = s.length() - 1;
        while (s.charAt(end) == ' ') end--;
        int start = end;
        while (start >= 0 && s.charAt(start) != ' ') start--;
        int length = end - start; // start is one place before the word, so nothing to add
        return length;
    }
}
