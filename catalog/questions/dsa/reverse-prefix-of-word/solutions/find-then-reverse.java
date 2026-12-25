class Solution {
    public String reversePrefix(String word, char ch) {
        // The part to reverse ends at the first ch. -1 means none was found.
        int end = -1;
        for (int i = 0; i < word.length(); i++) {
            char letter = word.charAt(i);
            if (letter == ch) {
                end = i;
                break;
            }
        }
        if (end == -1) {
            return word;
        }

        char[] letters = word.toCharArray();
        int left = 0, right = end;
        while (left < right) {
            char first = letters[left], last = letters[right];
            letters[left] = last;
            letters[right] = first;
            left++;
            right--;
        }
        return new String(letters);
    }
}
