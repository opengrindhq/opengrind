class Solution {
    public boolean canReorderPieces(String s, String t, int k) {
        int size = s.length() / k;
        List<String> piecesOfS = new ArrayList<>();
        List<String> piecesOfT = new ArrayList<>();
        for (int i = 0; i < s.length(); i += size) piecesOfS.add(s.substring(i, i + size));
        for (int i = 0; i < t.length(); i += size) piecesOfT.add(t.substring(i, i + size));
        Map<String, Integer> balance = new HashMap<>();
        for (String piece : piecesOfS) balance.merge(piece, 1, Integer::sum);
        for (String piece : piecesOfT) balance.merge(piece, -1, Integer::sum);
        for (int count : balance.values()) {
            if (count != 0) return false;
        }
        return true;
    }
}
