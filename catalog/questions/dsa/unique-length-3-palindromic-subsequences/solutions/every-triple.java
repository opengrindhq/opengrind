class Solution {
    public int countPalindromicSubsequence(String s) {
        Set<String> found = new HashSet<>();
        int n = s.length();
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                for (int k = j + 1; k < n; k++)
                    if (s.charAt(i) == s.charAt(k)) found.add("" + s.charAt(i) + s.charAt(j) + s.charAt(k));
        return found.size();
    }
}
