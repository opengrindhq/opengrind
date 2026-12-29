class Solution {
    public boolean isSubstringPresent(String s) {
        Set<String> pieces = new HashSet<>();
        for (int i = 0; i + 1 < s.length(); i++) {
            String piece = s.substring(i, i + 2);
            pieces.add(piece);
        }
        String backward = new StringBuilder(s).reverse().toString();
        for (int j = 0; j + 1 < backward.length(); j++) {
            String other = backward.substring(j, j + 2);
            if (pieces.contains(other)) return true;
        }
        return false;
    }
}
