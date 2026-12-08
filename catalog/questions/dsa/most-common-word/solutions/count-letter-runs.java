class Solution {
    public String mostCommonWord(String paragraph, String[] banned) {
        Set<String> bannedSet = new HashSet<>(Arrays.asList(banned));
        Map<String, Integer> counts = new HashMap<>();
        StringBuilder word = new StringBuilder();
        String text = paragraph.toLowerCase() + " ";
        for (int i = 0; i < text.length(); i++) {
            char ch = text.charAt(i);
            if (ch >= 'a' && ch <= 'z') {
                word.append(ch);
            } else if (word.length() > 0) {
                String w = word.toString();
                if (!bannedSet.contains(w)) counts.put(w, counts.getOrDefault(w, 0) + 1);
                word.setLength(0);
            }
        }
        String best = "";
        int bestCount = 0;
        for (Map.Entry<String, Integer> e : counts.entrySet()) {
            if (e.getValue() > bestCount) {
                best = e.getKey();
                bestCount = e.getValue();
            }
        }
        return best;
    }
}
