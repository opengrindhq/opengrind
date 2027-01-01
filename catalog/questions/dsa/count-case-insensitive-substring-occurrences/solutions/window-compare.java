class Solution {
    public int countOccurrences(String parent, String sub) {
        String p = parent.toLowerCase();
        String s = sub.toLowerCase();
        int m = s.length();
        int last = p.length() - m; // the last start that leaves room for s
        int count = 0;
        for (int start = 0; start <= last; start++) {
            String piece = p.substring(start, start + m);
            if (piece.equals(s)) count++;
        }
        return count;
    }
}
