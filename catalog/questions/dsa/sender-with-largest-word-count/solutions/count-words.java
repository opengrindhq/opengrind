class Solution {
    public String largestWordCount(String[] messages, String[] senders) {
        Map<String, Integer> counts = new HashMap<>();
        for (int i = 0; i < messages.length; i++) {
            int words = messages[i].split(" ").length;
            counts.merge(senders[i], words, Integer::sum);
        }
        String best = null;
        int bestCount = -1;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            String name = entry.getKey();
            int words = entry.getValue();
            if (words > bestCount || (words == bestCount && name.compareTo(best) > 0)) {
                best = name;
                bestCount = words;
            }
        }
        return best;
    }
}
