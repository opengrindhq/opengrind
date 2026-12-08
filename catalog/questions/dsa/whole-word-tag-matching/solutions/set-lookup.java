class Solution {
    public List<String> wholeWordTags(String sentence, String[] tags) {
        Set<String> words = new HashSet<>();
        for (String w : sentence.toLowerCase().split(" +")) {
            if (!w.isEmpty()) words.add(w);
        }
        List<String> out = new ArrayList<>();
        for (String tag : tags) {
            if (words.contains(tag.toLowerCase())) out.add(tag);
        }
        return out;
    }
}
