class Solution {
    public boolean checkStrings(String s1, String s2) {
        char[] letters = s2.toCharArray();
        for (int i = 0; i < s1.length(); i++) {
            char wanted = s1.charAt(i);
            int look = i;
            while (look < letters.length && letters[look] != wanted) look += 2;
            if (look >= letters.length) return false;
            letters[look] = letters[i];
            letters[i] = wanted;
        }
        return true;
    }
}
