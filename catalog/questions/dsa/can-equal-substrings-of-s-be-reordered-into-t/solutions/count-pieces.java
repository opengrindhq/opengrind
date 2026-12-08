class Solution {
    public boolean canReorderPieces(String s, String t, int k) {
        int size = s.length() / k;
        Map<String, Integer> balance = new HashMap<>();
        for (int i = 0; i < s.length(); i += size) {
            balance.merge(s.substring(i, i + size), 1, Integer::sum);
        }
        for (int i = 0; i < t.length(); i += size) {
            balance.merge(t.substring(i, i + size), -1, Integer::sum);
        }
        for (int count : balance.values()) {
            if (count != 0) return false;
        }
        return true;
    }
}
