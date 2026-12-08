class Solution {
    public String arrangeWords(String text) {
        String[] words = text.split(" ");
        int longest = 0;
        for (String w : words) longest = Math.max(longest, w.length());
        // Words go into the bucket for their length in reading order, so equal-length words keep their order.
        List<List<String>> buckets = new ArrayList<>();
        for (int i = 0; i <= longest; i++) buckets.add(new ArrayList<>());
        for (String w : words) buckets.get(w.length()).add(w.toLowerCase());
        StringBuilder sb = new StringBuilder();
        for (List<String> bucket : buckets) {
            for (String w : bucket) {
                if (sb.length() > 0) sb.append(' ');
                sb.append(w);
            }
        }
        sb.setCharAt(0, Character.toUpperCase(sb.charAt(0)));
        return sb.toString();
    }
}
