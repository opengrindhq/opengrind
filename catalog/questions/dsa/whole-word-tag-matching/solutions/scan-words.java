class Solution {
    public List<String> wholeWordTags(String sentence, String[] tags) {
        String[] words = sentence.toLowerCase().split(" +");
        List<String> result = new ArrayList<>();
        for (String tag : tags) {
            String lowered = tag.toLowerCase();
            for (int i = 0; i < words.length; i++) {
                if (words[i].equals(lowered)) {
                    result.add(tag);
                    break;
                }
            }
        }
        return result;
    }
}
