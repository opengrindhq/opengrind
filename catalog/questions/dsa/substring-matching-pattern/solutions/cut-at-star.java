class Solution {
    public boolean hasMatch(String s, String p) {
        int star = p.indexOf('*');
        String head = p.substring(0, star);
        String tail = p.substring(star + 1);
        int start = s.indexOf(head);
        if (start == -1) {
            return false;
        }
        return s.indexOf(tail, start + head.length()) != -1;
    }
}
