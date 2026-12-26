class Solution {
    public boolean areAlmostEqual(String s1, String s2) {
        if (s1.equals(s2)) return true;
        int n = s1.length();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                char[] letters = s1.toCharArray();
                letters[i] = s1.charAt(j);
                letters[j] = s1.charAt(i);
                if (new String(letters).equals(s2)) return true;
            }
        }
        return false;
    }
}
