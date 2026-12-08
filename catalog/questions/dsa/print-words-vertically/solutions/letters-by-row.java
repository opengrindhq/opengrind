class Solution {
    public List<String> printVertically(String s) {
        String[] words = s.split(" ");
        int longest = 0;
        for (String w : words) {
            longest = Math.max(longest, w.length());
        }
        List<String> rows = new ArrayList<>();
        for (int i = 0; i < longest; i++) {
            StringBuilder row = new StringBuilder();
            for (String w : words) {
                row.append(i < w.length() ? w.charAt(i) : ' ');
            }
            int end = row.length();
            while (end > 0 && row.charAt(end - 1) == ' ') {
                end--;
            }
            rows.add(row.substring(0, end));
        }
        return rows;
    }
}
