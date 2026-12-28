class Solution {
    public List<String> printVertically(String s) {
        String[] words = s.split(" ");
        int longest = 0;
        for (String word : words) {
            longest = Math.max(longest, word.length());
        }
        List<String> rows = new ArrayList<>();
        for (int i = 0; i < longest; i++) {
            StringBuilder padded = new StringBuilder();
            for (String word : words) {
                padded.append(i < word.length() ? word.charAt(i) : ' ');
            }
            int end = padded.length();
            while (end > 0 && padded.charAt(end - 1) == ' ') {
                end--;
            }
            String row = padded.substring(0, end);
            rows.add(row);
        }
        return rows;
    }
}
