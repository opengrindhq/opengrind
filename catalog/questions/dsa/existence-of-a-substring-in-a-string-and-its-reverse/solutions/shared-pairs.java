class Solution {
    public boolean isSubstringPresent(String s) {
        Set<String> pairs = new HashSet<>();
        for (int i = 0; i + 1 < s.length(); i++) pairs.add(s.substring(i, i + 2));
        String reversed = new StringBuilder(s).reverse().toString();
        for (int i = 0; i + 1 < reversed.length(); i++) {
            if (pairs.contains(reversed.substring(i, i + 2))) return true;
        }
        return false;
    }
}
