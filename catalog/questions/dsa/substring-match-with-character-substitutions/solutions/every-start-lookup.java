class Solution {
    public boolean matchWithSubstitutions(String s, String sub, char[][] mappings) {
        Set<Integer> allowed = new HashSet<>();
        for (char[] pair : mappings) allowed.add(pair[0] << 16 | pair[1]);
        int m = sub.length();
        for (int start = 0; start + m <= s.length(); start++) {
            boolean fits = true;
            for (int k = 0; k < m && fits; k++) {
                char want = sub.charAt(k), got = s.charAt(start + k);
                fits = got == want || allowed.contains(want << 16 | got);
            }
            if (fits) return true;
        }
        return false;
    }
}
