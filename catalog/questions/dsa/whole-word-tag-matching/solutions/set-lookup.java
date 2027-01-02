class Solution {
    public List<String> wholeWordTags(String sentence, String[] tags) {
        Set<String> words = new HashSet<>();
        for (String word : sentence.toLowerCase().split(" +")) {
            if (!word.isEmpty()) words.add(word);
        }
        List<String> result = new ArrayList<>();
        for (String tag : tags) {
            String lowered = tag.toLowerCase();
            if (words.contains(lowered)) result.add(tag);
        }
        return result;
    }
}
