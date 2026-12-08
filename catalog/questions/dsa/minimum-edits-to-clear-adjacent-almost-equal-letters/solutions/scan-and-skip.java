class Solution {
    public int removeAlmostEqualCharacters(String word) {
        int count = 0;
        int i = 1;
        while (i < word.length()) {
            if (Math.abs(word.charAt(i) - word.charAt(i - 1)) <= 1) {
                // Change this letter to one that clashes with neither neighbor, then skip the letter after it.
                count++;
                i += 2;
            } else {
                i++;
            }
        }
        return count;
    }
}
