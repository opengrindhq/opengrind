class Solution {
    public boolean checkStrings(String s1, String s2) {
        char[] letters = s2.toCharArray();
        for (int i = 0; i < s1.length(); i++) {
            char wanted = s1.charAt(i);
            int found = i;
            while (found < letters.length && letters[found] != wanted) found += 2;
            if (found >= letters.length) return false;
            letters[found] = letters[i];
            letters[i] = wanted;
        }
        return true;
    }
}
