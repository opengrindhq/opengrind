class Solution {
    public int[] countVowelsConsonantsSpaces(String s) {
        int vowels = 0, consonants = 0, spaces = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            char lowered = Character.toLowerCase(ch);
            if (ch == ' ') {
                spaces++;
            } else if ("aeiou".indexOf(lowered) >= 0) {
                vowels++;
            } else {
                consonants++;
            }
        }
        return new int[] {vowels, consonants, spaces};
    }
}
