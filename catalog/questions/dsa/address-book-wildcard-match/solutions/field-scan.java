class Solution {
    public boolean addressMatch(List<List<String>> addresses, List<String> query) {
        for (List<String> address : addresses) {
            boolean matches = true;
            for (int i = 0; i < 4; i++) {
                String q = query.get(i);
                // An empty query field accepts any value.
                if (!q.isEmpty() && !q.equals(address.get(i))) {
                    matches = false;
                    break;
                }
            }
            if (matches) return true;
        }
        return false;
    }
}
