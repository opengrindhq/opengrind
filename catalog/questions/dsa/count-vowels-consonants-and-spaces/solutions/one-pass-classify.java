class Solution {
    public int[] countVowelsConsonantsSpaces(String s) {
        int vowels = 0, consonants = 0, spaces = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (ch == ' ') {
                spaces++;
            } else if ("aeiou".indexOf(Character.toLowerCase(ch)) >= 0) {
                vowels++;
            } else {
                consonants++;
            }
        }
        return new int[] {vowels, consonants, spaces};
    }
}
