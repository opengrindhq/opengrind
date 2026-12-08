class Solution {
    public int countDistinctSubstrings(String password, int k) {
        Set<String> seen = new HashSet<>();
        for (int i = 0; i + k <= password.length(); i++) {
            seen.add(password.substring(i, i + k));
        }
        return seen.size();
    }
}
