class Solution {
    public String oddString(String[] words) {
        List<String> keys = new ArrayList<>();
        Map<String, Integer> counts = new HashMap<>();
        for (String w : words) {
            StringBuilder key = new StringBuilder();
            for (int i = 0; i + 1 < w.length(); i++) {
                key.append(w.charAt(i + 1) - w.charAt(i)).append(',');
            }
            keys.add(key.toString());
            counts.merge(key.toString(), 1, Integer::sum);
        }
        for (int i = 0; i < words.length; i++) {
            if (counts.get(keys.get(i)) == 1) return words[i];
        }
        return "";
    }
}
