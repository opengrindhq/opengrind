class Solution {
    public String removeOccurrences(String s, String part) {
        while (s.contains(part)) {
            int i = s.indexOf(part);
            int end = i + part.length();
            s = s.substring(0, i) + s.substring(end);
        }
        return s;
    }
}
