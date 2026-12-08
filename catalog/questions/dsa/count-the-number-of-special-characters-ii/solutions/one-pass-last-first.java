class Solution {
    public int numberOfSpecialChars(String word) {
        int[] lastLower = new int[26];
        int[] firstUpper = new int[26];
        Arrays.fill(lastLower, -1);
        Arrays.fill(firstUpper, -1);
        for (int i = 0; i < word.length(); i++) {
            char ch = word.charAt(i);
            if (Character.isLowerCase(ch)) {
                lastLower[ch - 'a'] = i;
            } else if (firstUpper[ch - 'A'] == -1) {
                firstUpper[ch - 'A'] = i;
            }
        }
        int count = 0;
        for (int c = 0; c < 26; c++) {
            if (lastLower[c] != -1 && firstUpper[c] != -1 && lastLower[c] < firstUpper[c]) count++;
        }
        return count;
    }
}
