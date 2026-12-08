class Solution {
    public int countOccurrences(String parent, String sub) {
        String p = parent.toLowerCase();
        String s = sub.toLowerCase();
        int count = 0;
        for (int i = 0; i + s.length() <= p.length(); i++) {
            if (p.startsWith(s, i)) count++;
        }
        return count;
    }
}
