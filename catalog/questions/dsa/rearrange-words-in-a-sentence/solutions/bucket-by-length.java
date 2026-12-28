class Solution {
    public String arrangeWords(String text) {
        String[] words = text.split(" ");
        int longest = 0;
        for (String word : words) longest = Math.max(longest, word.length());
        List<List<String>> buckets = new ArrayList<>();
        for (int size = 0; size <= longest; size++) buckets.add(new ArrayList<>());
        // Words go into the bucket for their length in reading order, so equal-length words keep their order.
        for (String word : words) {
            int length = word.length();
            String lowered = word.toLowerCase();
            buckets.get(length).add(lowered);
        }
        List<String> ordered = new ArrayList<>();
        for (int size = 1; size <= longest; size++) ordered.addAll(buckets.get(size));
        String sentence = String.join(" ", ordered);
        String result = Character.toUpperCase(sentence.charAt(0)) + sentence.substring(1);
        return result;
    }
}
