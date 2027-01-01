class Solution {
    public boolean canReorderPieces(String s, String t, int k) {
        int size = s.length() / k;
        List<String> pieces = new ArrayList<>();
        for (int i = 0; i < s.length(); i += size) pieces.add(s.substring(i, i + size));
        return tryOrders(pieces, new boolean[pieces.size()], new ArrayList<>(), t);
    }

    // Fills the next place of order with each unused piece in turn.
    private boolean tryOrders(List<String> pieces, boolean[] used, List<String> order, String t) {
        if (order.size() == pieces.size()) {
            String joined = String.join("", order);
            return joined.equals(t);
        }
        for (int p = 0; p < pieces.size(); p++) {
            if (used[p]) continue;
            used[p] = true;
            order.add(pieces.get(p));
            if (tryOrders(pieces, used, order, t)) return true;
            order.remove(order.size() - 1);
            used[p] = false;
        }
        return false;
    }
}
