class Solution {
    public boolean matchWithSubstitutions(String s, String sub, char[][] mappings) {
        Set<Integer> allowed = new HashSet<>();
        for (char[] pair : mappings) allowed.add(pair[0] << 16 | pair[1]);
        int m = sub.length();
        for (int start = 0; start + m <= s.length(); start++) {
            boolean fits = true;
            for (int k = 0; k < m && fits; k++) {
                char got = s.charAt(start + k);
                if (got != sub.charAt(k) && !allowed.contains(sub.charAt(k) << 16 | got)) fits = false;
            }
            if (fits) return true;
        }
        return false;
    }
}
