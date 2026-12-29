class Solution {
    public int countDistinctSubstrings(String password, int k) {
        Set<String> seen = new HashSet<>();
        for (int i = 0; i + k <= password.length(); i++) {
            int end = i + k;
            String piece = password.substring(i, end);
            seen.add(piece);
        }
        return seen.size();
    }
}
