class Solution {
    public int numOfStrings(String[] patterns, String word) {
        int count = 0;
        for (String p : patterns) {
            int m = p.length();
            int last = word.length() - m;  // the last start where p fits
            for (int start = 0; start <= last; start++) {
                String window = word.substring(start, start + m);
                if (window.equals(p)) {
                    count++;
                    break;
                }
            }
        }
        return count;
    }
}
